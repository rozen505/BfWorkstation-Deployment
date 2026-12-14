from __future__ import annotations

from dataclasses import dataclass

import numpy as np
import pandas as pd

from .advanced_models import CandidateSpec, ResidualCorrectionModel, build_estimator
from .config import ProjectConfig
from .data_loader import safe_numeric_frame
from .experiments import _fold_metadata, _walk_forward_metric_rows, markdown_table
from .feature_groups import add_derived_features, burden_oxide_columns
from .metrics import regression_metrics
from .models import last_available_slag_prediction
from .physical_features import add_physical_features, candidate_feature_sets, prepare_feature_frame
from .validation import nested_expanding_walk_forward_splits


@dataclass(frozen=True)
class AlignmentVariant:
    name: str
    weights: dict[int, float]


def alignment_variants() -> list[AlignmentVariant]:
    return [
        AlignmentVariant("current", {0: 1.0}),
        AlignmentVariant("shift_1", {1: 1.0}),
        AlignmentVariant("shift_2", {2: 1.0}),
        AlignmentVariant("shift_3", {3: 1.0}),
        AlignmentVariant("mean_previous_2", {1: 0.5, 2: 0.5}),
        AlignmentVariant("mean_previous_3", {1: 1 / 3, 2: 1 / 3, 3: 1 / 3}),
        AlignmentVariant("weighted_current_previous", {0: 0.67, 1: 0.33}),
        AlignmentVariant("weighted_previous_3", {1: 0.5, 2: 0.3, 3: 0.2}),
        AlignmentVariant("weighted_current_4", {0: 0.4, 1: 0.3, 2: 0.2, 3: 0.1}),
    ]


def apply_burden_alignment(df: pd.DataFrame, variant: AlignmentVariant) -> pd.DataFrame:
    aligned = df.copy()
    for column in burden_oxide_columns(df):
        values = pd.to_numeric(df[column], errors="coerce")
        weighted = pd.Series(0.0, index=df.index, dtype=float)
        available_weight = pd.Series(0.0, index=df.index, dtype=float)
        for lag, weight in variant.weights.items():
            shifted = values.shift(lag)
            valid = shifted.notna()
            weighted = weighted.add(shifted.fillna(0.0) * weight, fill_value=0.0)
            available_weight = available_weight.add(valid.astype(float) * weight, fill_value=0.0)
        aligned[column] = weighted / available_weight.where(available_weight > 0)
    return aligned


def run_burden_alignment_experiment(
    df: pd.DataFrame,
    config: ProjectConfig,
) -> tuple[pd.DataFrame, pd.DataFrame, pd.DataFrame, pd.DataFrame]:
    base = add_derived_features(df, config.delay_threshold_minutes, config.shutdown_threshold_minutes)
    folds = nested_expanding_walk_forward_splits(
        base,
        n_splits=config.walk_forward.n_splits,
        min_train_fraction=config.walk_forward.min_train_fraction,
        tuning_fraction=config.walk_forward.tuning_fraction,
    )
    y = safe_numeric_frame(base, config.targets)
    prepared: dict[str, tuple[pd.DataFrame, pd.DataFrame]] = {}
    for variant in alignment_variants():
        enriched = add_physical_features(apply_burden_alignment(base, variant))
        columns = candidate_feature_sets(enriched)["slag_burden_full"]
        prepared[variant.name] = (enriched, prepare_feature_frame(enriched, columns))

    metric_rows: list[pd.DataFrame] = []
    selection_rows: list[dict[str, object]] = []
    prediction_rows: list[pd.DataFrame] = []
    variants = alignment_variants()
    for fold in folds:
        metadata = _fold_metadata(base, fold, config.time_column)
        fallback = y.loc[fold.train].mean()
        baseline = last_available_slag_prediction(base, config.targets, fallback=fallback)
        baseline_metrics = regression_metrics(y.loc[fold.evaluation], baseline.loc[fold.evaluation], config.targets)
        metric_rows.append(
            _walk_forward_metric_rows(
                baseline_metrics,
                model="last_available_slag",
                feature_set="slag_history_direct",
                metadata=metadata,
            )
        )

        best: tuple[float, AlignmentVariant, float] | None = None
        for variant in variants:
            enriched, x = prepared[variant.name]
            alpha, tuning_score = _select_alpha(
                enriched,
                x,
                y,
                fold.tuning_train,
                fold.tuning_validation,
                config,
            )
            if best is None or tuning_score < best[0]:
                best = (tuning_score, variant, alpha)
            prediction = _fit_predict(
                enriched,
                x,
                y,
                baseline,
                fold.train,
                fold.evaluation,
                config.targets,
                alpha,
            )
            metrics = regression_metrics(y.loc[fold.evaluation], prediction, config.targets)
            table = _walk_forward_metric_rows(
                metrics,
                model="residual_ridge_alignment",
                feature_set=variant.name,
                metadata=metadata,
                alpha=alpha,
                n_features=x.shape[1],
            )
            table["tuning_score"] = tuning_score
            metric_rows.append(table)
            prediction_rows.append(
                _prediction_frame(base, y, baseline, prediction, fold.evaluation, config.targets, fold.fold, variant.name)
            )

        assert best is not None
        tuning_score, selected_variant, selected_alpha = best
        selected_enriched, selected_x = prepared[selected_variant.name]
        selected_prediction = _fit_predict(
            selected_enriched,
            selected_x,
            y,
            baseline,
            fold.train,
            fold.evaluation,
            config.targets,
            selected_alpha,
        )
        selected_metrics = regression_metrics(y.loc[fold.evaluation], selected_prediction, config.targets)
        selected_table = _walk_forward_metric_rows(
            selected_metrics,
            model="residual_ridge_alignment",
            feature_set="nested_selected",
            metadata=metadata,
            alpha=selected_alpha,
            n_features=selected_x.shape[1],
        )
        selected_table["tuning_score"] = tuning_score
        selected_table["selected_alignment"] = selected_variant.name
        metric_rows.append(selected_table)
        prediction_rows.append(
            _prediction_frame(
                base,
                y,
                baseline,
                selected_prediction,
                fold.evaluation,
                config.targets,
                fold.fold,
                "nested_selected",
                selected_variant.name,
            )
        )
        selection_rows.append(
            {
                "fold": fold.fold,
                "selected_alignment": selected_variant.name,
                "selected_alpha": selected_alpha,
                "tuning_score": tuning_score,
            }
        )

    metrics = pd.concat(metric_rows, ignore_index=True)
    comparison = summarize_alignment_vs_current(metrics)
    selections = pd.DataFrame(selection_rows)
    predictions = pd.concat(prediction_rows, ignore_index=True)
    return metrics, comparison, selections, predictions


def summarize_alignment_vs_current(metrics: pd.DataFrame) -> pd.DataFrame:
    candidate = metrics[metrics["model"] == "residual_ridge_alignment"].copy()
    reference = candidate[candidate["feature_set"] == "current"][
        ["fold", "target", "mae", "rmse"]
    ].rename(columns={"mae": "reference_mae", "rmse": "reference_rmse"})
    joined = candidate.merge(reference, on=["fold", "target"], how="inner", validate="many_to_one")
    joined["mae_delta_vs_v1"] = joined["mae"] - joined["reference_mae"]
    joined["rmse_delta_vs_v1"] = joined["rmse"] - joined["reference_rmse"]

    rows = []
    for (feature_set, target), group in joined.groupby(["feature_set", "target"], sort=False):
        weights = group["n"].to_numpy(dtype=float)
        candidate_rmse = float(np.sqrt(np.average(group["rmse"] ** 2, weights=weights)))
        reference_rmse = float(np.sqrt(np.average(group["reference_rmse"] ** 2, weights=weights)))
        rows.append(
            {
                "alignment": feature_set,
                "target": target,
                "folds": int(group["fold"].nunique()),
                "folds_won_mae": int((group["mae_delta_vs_v1"] < -1e-12).sum()),
                "weighted_mae": float(np.average(group["mae"], weights=weights)),
                "v1_weighted_mae": float(np.average(group["reference_mae"], weights=weights)),
                "mae_delta_vs_v1": float(np.average(group["mae_delta_vs_v1"], weights=weights)),
                "weighted_rmse": candidate_rmse,
                "v1_weighted_rmse": reference_rmse,
                "rmse_delta_vs_v1": candidate_rmse - reference_rmse,
                "last_fold_mae_delta": float(group.loc[group["fold"].idxmax(), "mae_delta_vs_v1"]),
            }
        )
    return pd.DataFrame(rows)


def render_alignment_summary(comparison: pd.DataFrame, selections: pd.DataFrame) -> str:
    mean = comparison[comparison["target"] == "mean"].sort_values("mae_delta_vs_v1")
    columns = [
        "alignment",
        "folds_won_mae",
        "folds",
        "weighted_mae",
        "v1_weighted_mae",
        "mae_delta_vs_v1",
        "weighted_rmse",
        "rmse_delta_vs_v1",
        "last_fold_mae_delta",
    ]
    selected_counts = selections["selected_alignment"].value_counts().rename_axis("alignment").reset_index(name="folds_selected")
    nested = mean[mean["alignment"] == "nested_selected"].iloc[0]
    conclusion = (
        "Улучшенная привязка не принята: вложенный выбор не улучшил MAE/RMSE и выиграл менее 4 fold. "
        "Небольшие выигрыши фиксированных вариантов нестабильны и сопоставимы с вычислительным шумом. "
        "Для следующих этапов сохраняется текущая привязка v1."
        if nested["mae_delta_vs_v1"] >= 0 or nested["rmse_delta_vs_v1"] > 0 or nested["folds_won_mae"] < 4
        else "Вложенно выбранная привязка прошла предварительный порог и должна быть проверена итоговым gate."
    )
    return "\n".join(
        [
            "# Этап 1. Временная привязка загрузки",
            "",
            "Сравнивается одна и та же residual Ridge; меняется только временная привязка химии загрузки. `nested_selected` выбирает привязку и alpha исключительно на внутренней исторической tuning-части каждого fold.",
            "",
            "## Итоговые метрики",
            "",
            markdown_table(mean[columns]),
            "",
            "## Выбор внутри fold",
            "",
            markdown_table(selected_counts),
            "",
            "Отрицательная разница означает улучшение относительно текущей привязки v1.",
            "",
            "## Вывод",
            "",
            conclusion,
            "",
        ]
    )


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
    baseline: pd.DataFrame,
    train_index: pd.Index,
    evaluation_index: pd.Index,
    targets: list[str],
    alpha: float,
) -> np.ndarray:
    residual = y.loc[train_index] - baseline.loc[train_index]
    model = ResidualCorrectionModel(
        build_estimator(CandidateSpec("ridge", {"alpha": alpha}), x.shape[1], len(train_index))
    ).fit(x.loc[train_index], residual, y.loc[train_index])
    return model.predict(x.loc[evaluation_index], baseline.loc[evaluation_index])


def _prediction_frame(
    df: pd.DataFrame,
    y: pd.DataFrame,
    baseline: pd.DataFrame,
    prediction: np.ndarray,
    index: pd.Index,
    targets: list[str],
    fold: int,
    alignment: str,
    selected_alignment: str = "",
) -> pd.DataFrame:
    result = pd.DataFrame(
        {
            "row_index": index,
            "DateBeg": df.loc[index, "DateBeg"].astype(str).to_numpy(),
            "fold": fold,
            "alignment": alignment,
            "selected_alignment": selected_alignment,
        }
    )
    for position, target in enumerate(targets):
        result[f"actual_{target}"] = y.loc[index, target].to_numpy()
        result[f"baseline_{target}"] = baseline.loc[index, target].to_numpy()
        result[f"prediction_{target}"] = prediction[:, position]
    return result
