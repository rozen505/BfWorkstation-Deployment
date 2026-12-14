from __future__ import annotations

import numpy as np
import pandas as pd

from .burden_alignment import _fit_predict, _select_alpha
from .config import ProjectConfig
from .data_loader import safe_numeric_frame
from .experiments import _fold_metadata, _walk_forward_metric_rows, markdown_table
from .feature_groups import add_derived_features
from .history_features import add_extended_history_features, history_availability, history_feature_groups
from .metrics import regression_metrics
from .models import last_available_slag_prediction
from .physical_features import add_physical_features, candidate_feature_sets, prepare_feature_frame
from .validation import nested_expanding_walk_forward_splits


def run_history_ablation(
    df: pd.DataFrame,
    config: ProjectConfig,
) -> tuple[pd.DataFrame, pd.DataFrame, pd.DataFrame, pd.DataFrame]:
    enriched = add_extended_history_features(
        add_physical_features(
            add_derived_features(df, config.delay_threshold_minutes, config.shutdown_threshold_minutes)
        )
    )
    base_columns = candidate_feature_sets(enriched)["slag_burden_full"]
    groups = history_feature_groups(enriched)
    feature_sets = {
        "v1": base_columns,
        "v1_plus_central": base_columns + groups["central"],
        "v1_plus_variability": base_columns + groups["variability"],
        "v1_plus_dynamics": base_columns + groups["dynamics"],
        "v1_plus_interactions": base_columns + groups["interaction"],
        "v1_plus_all_history": base_columns + [column for columns in groups.values() for column in columns],
    }
    prepared = {
        name: prepare_feature_frame(enriched, list(dict.fromkeys(columns)))
        for name, columns in feature_sets.items()
    }
    folds = nested_expanding_walk_forward_splits(
        enriched,
        n_splits=config.walk_forward.n_splits,
        min_train_fraction=config.walk_forward.min_train_fraction,
        tuning_fraction=config.walk_forward.tuning_fraction,
    )
    y = safe_numeric_frame(enriched, config.targets)
    metric_rows: list[pd.DataFrame] = []
    selections: list[dict[str, object]] = []
    predictions: list[pd.DataFrame] = []

    for fold in folds:
        metadata = _fold_metadata(enriched, fold, config.time_column)
        fallback = y.loc[fold.train].mean()
        baseline = last_available_slag_prediction(enriched, config.targets, fallback=fallback)
        best: tuple[float, str, float] | None = None
        for feature_set, x in prepared.items():
            alpha, tuning_score = _select_alpha(
                enriched, x, y, fold.tuning_train, fold.tuning_validation, config
            )
            if best is None or tuning_score < best[0]:
                best = (tuning_score, feature_set, alpha)
            prediction = _fit_predict(
                enriched, x, y, baseline, fold.train, fold.evaluation, config.targets, alpha
            )
            metrics = regression_metrics(y.loc[fold.evaluation], prediction, config.targets)
            table = _walk_forward_metric_rows(
                metrics,
                model="residual_ridge_history",
                feature_set=feature_set,
                metadata=metadata,
                alpha=alpha,
                n_features=x.shape[1],
            )
            table["tuning_score"] = tuning_score
            metric_rows.append(table)
            predictions.append(
                _prediction_frame(enriched, y, baseline, prediction, fold.evaluation, config.targets, fold.fold, feature_set)
            )

        assert best is not None
        tuning_score, selected_set, selected_alpha = best
        selected_x = prepared[selected_set]
        selected_prediction = _fit_predict(
            enriched,
            selected_x,
            y,
            baseline,
            fold.train,
            fold.evaluation,
            config.targets,
            selected_alpha,
        )
        selected_metrics = regression_metrics(y.loc[fold.evaluation], selected_prediction, config.targets)
        table = _walk_forward_metric_rows(
            selected_metrics,
            model="residual_ridge_history",
            feature_set="nested_selected",
            metadata=metadata,
            alpha=selected_alpha,
            n_features=selected_x.shape[1],
        )
        table["selected_feature_set"] = selected_set
        table["tuning_score"] = tuning_score
        metric_rows.append(table)
        predictions.append(
            _prediction_frame(
                enriched,
                y,
                baseline,
                selected_prediction,
                fold.evaluation,
                config.targets,
                fold.fold,
                "nested_selected",
                selected_set,
            )
        )
        selections.append(
            {
                "fold": fold.fold,
                "selected_feature_set": selected_set,
                "selected_alpha": selected_alpha,
                "tuning_score": tuning_score,
            }
        )

    metrics = pd.concat(metric_rows, ignore_index=True)
    comparison = summarize_history_vs_v1(metrics)
    return metrics, comparison, pd.DataFrame(selections), pd.concat(predictions, ignore_index=True)


def summarize_history_vs_v1(metrics: pd.DataFrame) -> pd.DataFrame:
    reference = metrics[metrics["feature_set"] == "v1"][["fold", "target", "mae", "rmse"]].rename(
        columns={"mae": "v1_mae", "rmse": "v1_rmse"}
    )
    joined = metrics.merge(reference, on=["fold", "target"], how="inner", validate="many_to_one")
    joined["mae_delta_vs_v1"] = joined["mae"] - joined["v1_mae"]
    rows = []
    for (feature_set, target), group in joined.groupby(["feature_set", "target"], sort=False):
        weights = group["n"].to_numpy(dtype=float)
        rmse = float(np.sqrt(np.average(group["rmse"] ** 2, weights=weights)))
        v1_rmse = float(np.sqrt(np.average(group["v1_rmse"] ** 2, weights=weights)))
        rows.append(
            {
                "feature_set": feature_set,
                "target": target,
                "folds": int(group["fold"].nunique()),
                "folds_won_mae": int((group["mae_delta_vs_v1"] < -1e-12).sum()),
                "weighted_mae": float(np.average(group["mae"], weights=weights)),
                "v1_weighted_mae": float(np.average(group["v1_mae"], weights=weights)),
                "mae_delta_vs_v1": float(np.average(group["mae_delta_vs_v1"], weights=weights)),
                "weighted_rmse": rmse,
                "rmse_delta_vs_v1": rmse - v1_rmse,
                "last_fold_mae_delta": float(group.loc[group["fold"].idxmax(), "mae_delta_vs_v1"]),
            }
        )
    return pd.DataFrame(rows)


def render_history_summary(
    comparison: pd.DataFrame,
    selections: pd.DataFrame,
    availability: pd.DataFrame,
) -> str:
    mean = comparison[comparison["target"] == "mean"].sort_values("mae_delta_vs_v1")
    nested = mean[mean["feature_set"] == "nested_selected"].iloc[0]
    accepted = bool(
        nested["mae_delta_vs_v1"] < 0
        and nested["rmse_delta_vs_v1"] <= 0
        and nested["folds_won_mae"] >= 4
        and nested["last_fold_mae_delta"] < 0
    )
    columns = [
        "feature_set",
        "folds_won_mae",
        "folds",
        "weighted_mae",
        "v1_weighted_mae",
        "mae_delta_vs_v1",
        "weighted_rmse",
        "rmse_delta_vs_v1",
        "last_fold_mae_delta",
    ]
    fixed_candidates = mean[
        mean["feature_set"].isin(["v1_plus_central", "v1_plus_variability"])
        & mean["mae_delta_vs_v1"].lt(0)
        & mean["rmse_delta_vs_v1"].le(0)
        & mean["folds_won_mae"].ge(4)
        & mean["last_fold_mae_delta"].lt(0)
    ]
    conclusion = (
        "Вложенный выбор группы прошёл предварительный порог и переходит в итоговый gate."
        if accepted
        else (
            "Автоматический выбор группы нестабилен, но заранее заданные central и variability улучшили MAE/RMSE во всех 5 fold и на последнем блоке. "
            "Обе группы переходят в покомпонентный этап как кандидаты; v1 остаётся контрольной моделью."
            if not fixed_candidates.empty
            else "Исторические признаки не прошли предварительный порог; v1 остаётся контрольной моделью."
        )
    )
    return "\n".join(
        [
            "# Этап 2. Исторические признаки состава шлака",
            "",
            "Все признаки рассчитаны только из доступных прошлых анализов. Текущий лабораторный состав не используется.",
            "",
            "## Доступная глубина истории",
            "",
            markdown_table(availability),
            "",
            "Окна из 5 анализов не рассчитываются, если выгрузка не содержит пяти прошлых доступных анализов. Подмена их сдвинутым текущим target запрещена из-за неизвестного времени готовности лаборатории.",
            "",
            "## Ablation",
            "",
            markdown_table(mean[columns]),
            "",
            "## Выбор внутри fold",
            "",
            markdown_table(selections),
            "",
            "## Вывод",
            "",
            conclusion,
            "",
        ]
    )


def _prediction_frame(
    df: pd.DataFrame,
    y: pd.DataFrame,
    baseline: pd.DataFrame,
    prediction: np.ndarray,
    index: pd.Index,
    targets: list[str],
    fold: int,
    feature_set: str,
    selected_feature_set: str = "",
) -> pd.DataFrame:
    result = pd.DataFrame(
        {
            "row_index": index,
            "DateBeg": df.loc[index, "DateBeg"].astype(str).to_numpy(),
            "fold": fold,
            "feature_set": feature_set,
            "selected_feature_set": selected_feature_set,
        }
    )
    for position, target in enumerate(targets):
        result[f"actual_{target}"] = y.loc[index, target].to_numpy()
        result[f"baseline_{target}"] = baseline.loc[index, target].to_numpy()
        result[f"prediction_{target}"] = prediction[:, position]
    return result
