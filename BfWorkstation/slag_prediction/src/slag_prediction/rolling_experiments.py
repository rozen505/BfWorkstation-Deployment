from __future__ import annotations

import numpy as np
import pandas as pd

from .advanced_models import CandidateSpec, ResidualCorrectionModel, build_estimator
from .config import ProjectConfig
from .data_loader import safe_numeric_frame
from .experiments import _fold_metadata, _walk_forward_metric_rows, markdown_table
from .feature_groups import add_derived_features
from .metrics import regression_metrics
from .models import last_available_slag_prediction
from .physical_features import add_physical_features, candidate_feature_sets, prepare_feature_frame
from .validation import nested_expanding_walk_forward_splits


WINDOWS: dict[str, int | None] = {
    "expanding": None,
    "rolling_400": 400,
    "rolling_600": 600,
    "rolling_800": 800,
    "rolling_1000": 1000,
}


def run_rolling_experiment(
    df: pd.DataFrame,
    config: ProjectConfig,
) -> tuple[pd.DataFrame, pd.DataFrame, pd.DataFrame, pd.DataFrame, pd.DataFrame, pd.DataFrame]:
    enriched = add_physical_features(
        add_derived_features(df, config.delay_threshold_minutes, config.shutdown_threshold_minutes)
    )
    columns = candidate_feature_sets(enriched)["slag_burden_full"]
    x = prepare_feature_frame(enriched, columns)
    y = safe_numeric_frame(enriched, config.targets)
    folds = nested_expanding_walk_forward_splits(
        enriched,
        n_splits=config.walk_forward.n_splits,
        min_train_fraction=config.walk_forward.min_train_fraction,
        tuning_fraction=config.walk_forward.tuning_fraction,
    )
    metric_rows: list[pd.DataFrame] = []
    selection_rows: list[dict[str, object]] = []
    prediction_rows: list[pd.DataFrame] = []
    coefficient_rows: list[dict[str, object]] = []

    for fold in folds:
        metadata = _fold_metadata(enriched, fold, config.time_column)
        candidates: list[tuple[float, str, float]] = []
        for strategy, window in WINDOWS.items():
            tuning_train = _window_index(fold.tuning_train, window)
            alpha, score = _select_alpha(
                enriched, x, y, tuning_train, fold.tuning_validation, config
            )
            candidates.append((score, strategy, alpha))

            outer_train = _window_index(fold.train, window)
            prediction, model, baseline = _fit_predict(
                enriched, x, y, outer_train, fold.evaluation, config.targets, alpha
            )
            metrics = regression_metrics(y.loc[fold.evaluation], prediction, config.targets)
            table = _walk_forward_metric_rows(
                metrics,
                model="residual_ridge_window",
                feature_set=strategy,
                metadata=metadata,
                alpha=alpha,
                n_features=x.shape[1],
            )
            table["effective_train_rows"] = len(outer_train)
            table["tuning_score"] = score
            metric_rows.append(table)
            prediction_rows.append(
                _prediction_frame(enriched, y, baseline, prediction, fold.evaluation, config.targets, fold.fold, strategy)
            )
            coefficient_rows.extend(
                _coefficient_rows(model, x.columns, config.targets, fold.fold, strategy, len(outer_train))
            )

        score, selected_strategy, selected_alpha = min(candidates, key=lambda item: item[0])
        selected_window = WINDOWS[selected_strategy]
        selected_train = _window_index(fold.train, selected_window)
        selected_prediction, selected_model, selected_baseline = _fit_predict(
            enriched, x, y, selected_train, fold.evaluation, config.targets, selected_alpha
        )
        selected_metrics = regression_metrics(y.loc[fold.evaluation], selected_prediction, config.targets)
        table = _walk_forward_metric_rows(
            selected_metrics,
            model="residual_ridge_window",
            feature_set="nested_selected",
            metadata=metadata,
            alpha=selected_alpha,
            n_features=x.shape[1],
        )
        table["selected_window"] = selected_strategy
        table["effective_train_rows"] = len(selected_train)
        table["tuning_score"] = score
        metric_rows.append(table)
        prediction_rows.append(
            _prediction_frame(
                enriched,
                y,
                selected_baseline,
                selected_prediction,
                fold.evaluation,
                config.targets,
                fold.fold,
                "nested_selected",
                selected_strategy,
            )
        )
        coefficient_rows.extend(
            _coefficient_rows(
                selected_model, x.columns, config.targets, fold.fold, "nested_selected", len(selected_train)
            )
        )
        selection_rows.append(
            {
                "fold": fold.fold,
                "selected_window": selected_strategy,
                "selected_alpha": selected_alpha,
                "effective_train_rows": len(selected_train),
                "tuning_score": score,
            }
        )

    metrics = pd.concat(metric_rows, ignore_index=True)
    comparison = summarize_windows_vs_expanding(metrics)
    coefficients = pd.DataFrame(coefficient_rows)
    stability = summarize_coefficient_stability(coefficients)
    return metrics, comparison, pd.DataFrame(selection_rows), pd.concat(prediction_rows, ignore_index=True), coefficients, stability


def summarize_windows_vs_expanding(metrics: pd.DataFrame) -> pd.DataFrame:
    reference = metrics[metrics["feature_set"] == "expanding"][["fold", "target", "mae", "rmse"]].rename(
        columns={"mae": "expanding_mae", "rmse": "expanding_rmse"}
    )
    joined = metrics.merge(reference, on=["fold", "target"], how="inner", validate="many_to_one")
    joined["mae_delta_vs_expanding"] = joined["mae"] - joined["expanding_mae"]
    rows = []
    for (strategy, target), group in joined.groupby(["feature_set", "target"], sort=False):
        weights = group["n"].to_numpy(dtype=float)
        rmse = float(np.sqrt(np.average(group["rmse"] ** 2, weights=weights)))
        ref_rmse = float(np.sqrt(np.average(group["expanding_rmse"] ** 2, weights=weights)))
        rows.append(
            {
                "window_strategy": strategy,
                "target": target,
                "folds": int(group["fold"].nunique()),
                "folds_won_mae": int((group["mae_delta_vs_expanding"] < -1e-12).sum()),
                "weighted_mae": float(np.average(group["mae"], weights=weights)),
                "expanding_weighted_mae": float(np.average(group["expanding_mae"], weights=weights)),
                "mae_delta_vs_expanding": float(np.average(group["mae_delta_vs_expanding"], weights=weights)),
                "weighted_rmse": rmse,
                "rmse_delta_vs_expanding": rmse - ref_rmse,
                "last_fold_mae_delta": float(group.loc[group["fold"].idxmax(), "mae_delta_vs_expanding"]),
            }
        )
    return pd.DataFrame(rows)


def summarize_coefficient_stability(coefficients: pd.DataFrame) -> pd.DataFrame:
    rows = []
    for (strategy, target), group in coefficients.groupby(["window_strategy", "target"], sort=False):
        pivot = group.pivot_table(index="fold", columns="feature", values="coefficient", aggfunc="first").fillna(0.0)
        vectors = pivot.to_numpy(dtype=float)
        similarities = []
        for i in range(len(vectors)):
            for j in range(i + 1, len(vectors)):
                denominator = np.linalg.norm(vectors[i]) * np.linalg.norm(vectors[j])
                if denominator > 0:
                    similarities.append(float(np.dot(vectors[i], vectors[j]) / denominator))
        sign_agreement = group.groupby("feature")["coefficient"].apply(
            lambda values: max((values > 0).mean(), (values < 0).mean())
        )
        rows.append(
            {
                "window_strategy": strategy,
                "target": target,
                "mean_pairwise_cosine": float(np.mean(similarities)) if similarities else np.nan,
                "min_pairwise_cosine": float(np.min(similarities)) if similarities else np.nan,
                "median_feature_sign_agreement": float(sign_agreement.median()),
                "folds": int(pivot.shape[0]),
            }
        )
    return pd.DataFrame(rows)


def render_rolling_summary(
    comparison: pd.DataFrame,
    selections: pd.DataFrame,
    stability: pd.DataFrame,
) -> str:
    mean = comparison[comparison["target"] == "mean"].sort_values("mae_delta_vs_expanding")
    nested = mean[mean["window_strategy"] == "nested_selected"].iloc[0]
    accepted = bool(
        nested["mae_delta_vs_expanding"] < 0
        and nested["rmse_delta_vs_expanding"] <= 0
        and nested["folds_won_mae"] >= 4
        and nested["last_fold_mae_delta"] < 0
    )
    conclusion = (
        "Rolling-стратегия проходит предварительный порог."
        if accepted
        else "Rolling-окно не улучшает expanding устойчиво; для итоговой модели сохраняется обучение на всей доступной истории."
    )
    return "\n".join(
        [
            "# Этап 5. Expanding и rolling window",
            "",
            "Размер окна и alpha выбираются только на внутренней исторической tuning-части каждого fold.",
            "",
            "## Метрики",
            "",
            markdown_table(mean),
            "",
            "## Выбор окна внутри fold",
            "",
            markdown_table(selections),
            "",
            "## Стабильность коэффициентов",
            "",
            markdown_table(stability),
            "",
            "## Рекомендация по переобучению",
            "",
            "Переобучать по накоплению новых выпусков и по событию дрейфа, сохраняя expanding history, если rolling не проходит gate. Обязательное внеплановое переобучение требуется после изменения схемы выгрузки или материального баланса.",
            "",
            "## Вывод",
            "",
            conclusion,
            "",
        ]
    )


def _window_index(index: pd.Index, window: int | None) -> pd.Index:
    if window is None or len(index) <= window:
        return index
    return index[-window:]


def _select_alpha(
    df: pd.DataFrame,
    x: pd.DataFrame,
    y: pd.DataFrame,
    train_index: pd.Index,
    validation_index: pd.Index,
    config: ProjectConfig,
) -> tuple[float, float]:
    fallback = y.loc[train_index].mean()
    baseline = last_available_slag_prediction(df, config.targets, fallback=fallback)
    residual = y.loc[train_index] - baseline.loc[train_index]
    best_alpha = config.ridge_alphas[0]
    best_score = np.inf
    for alpha in config.ridge_alphas:
        model = ResidualCorrectionModel(
            build_estimator(CandidateSpec("ridge", {"alpha": alpha}), x.shape[1], len(train_index))
        ).fit(x.loc[train_index], residual, y.loc[train_index])
        prediction = model.predict(x.loc[validation_index], baseline.loc[validation_index])
        metrics = regression_metrics(y.loc[validation_index], prediction, config.targets)
        score = float(metrics["mae"].mean() + 0.25 * metrics["rmse"].mean())
        if score < best_score:
            best_alpha = alpha
            best_score = score
    return best_alpha, best_score


def _fit_predict(
    df: pd.DataFrame,
    x: pd.DataFrame,
    y: pd.DataFrame,
    train_index: pd.Index,
    evaluation_index: pd.Index,
    targets: list[str],
    alpha: float,
) -> tuple[np.ndarray, ResidualCorrectionModel, pd.DataFrame]:
    fallback = y.loc[train_index].mean()
    baseline = last_available_slag_prediction(df, targets, fallback=fallback)
    residual = y.loc[train_index] - baseline.loc[train_index]
    model = ResidualCorrectionModel(
        build_estimator(CandidateSpec("ridge", {"alpha": alpha}), x.shape[1], len(train_index))
    ).fit(x.loc[train_index], residual, y.loc[train_index])
    prediction = model.predict(x.loc[evaluation_index], baseline.loc[evaluation_index])
    return prediction, model, baseline


def _coefficient_rows(
    model: ResidualCorrectionModel,
    original_columns: pd.Index,
    targets: list[str],
    fold: int,
    strategy: str,
    n_train: int,
) -> list[dict[str, object]]:
    pipeline = model.estimator.estimator_
    names = pipeline.named_steps["imputer"].get_feature_names_out(original_columns)
    coefficients = np.asarray(pipeline.named_steps["model"].coef_, dtype=float)
    rows = []
    for target_index, target in enumerate(targets):
        for feature_index, feature in enumerate(names):
            rows.append(
                {
                    "fold": fold,
                    "window_strategy": strategy,
                    "target": target,
                    "feature": str(feature),
                    "coefficient": float(coefficients[target_index, feature_index]),
                    "n_train": n_train,
                }
            )
    return rows


def _prediction_frame(
    df: pd.DataFrame,
    y: pd.DataFrame,
    baseline: pd.DataFrame,
    prediction: np.ndarray,
    index: pd.Index,
    targets: list[str],
    fold: int,
    strategy: str,
    selected_window: str = "",
) -> pd.DataFrame:
    result = pd.DataFrame(
        {
            "row_index": index,
            "DateBeg": df.loc[index, "DateBeg"].astype(str).to_numpy(),
            "fold": fold,
            "window_strategy": strategy,
            "selected_window": selected_window,
        }
    )
    for position, target in enumerate(targets):
        result[f"actual_{target}"] = y.loc[index, target].to_numpy()
        result[f"baseline_{target}"] = baseline.loc[index, target].to_numpy()
        result[f"prediction_{target}"] = prediction[:, position]
    return result
