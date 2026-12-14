from __future__ import annotations

import numpy as np
import pandas as pd

from .burden_alignment import _fit_predict, _select_alpha
from .config import ProjectConfig
from .data_loader import safe_numeric_frame
from .experiments import _fold_metadata, _walk_forward_metric_rows, markdown_table
from .feature_groups import add_derived_features
from .metrics import regression_metrics
from .models import last_available_slag_prediction
from .physical_features import add_physical_features, candidate_feature_sets, prepare_feature_frame
from .schema import PROCESS_PREFIXES
from .validation import nested_expanding_walk_forward_splits


def run_asutp_group_ablation(
    df: pd.DataFrame,
    config: ProjectConfig,
) -> tuple[pd.DataFrame, pd.DataFrame, pd.DataFrame]:
    enriched = add_physical_features(
        add_derived_features(df, config.delay_threshold_minutes, config.shutdown_threshold_minutes)
    )
    base_columns = candidate_feature_sets(enriched)["slag_burden_full"]
    groups = {
        prefix: [
            column for column in enriched.columns if column.startswith(f"process_summary_{prefix}_")
        ]
        for prefix in PROCESS_PREFIXES
    }
    groups = {name: columns for name, columns in groups.items() if columns}
    feature_sets = {"v1_asutp_subset": base_columns}
    feature_sets.update({f"v1_plus_{name}": base_columns + columns for name, columns in groups.items()})
    feature_sets["v1_plus_all_asutp"] = base_columns + [column for columns in groups.values() for column in columns]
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
    metric_rows = []
    selections = []
    for fold in folds:
        metadata = _fold_metadata(enriched, fold, config.time_column)
        fallback = y.loc[fold.train].mean()
        baseline = last_available_slag_prediction(enriched, config.targets, fallback=fallback)
        candidates = []
        for feature_set, x in prepared.items():
            alpha, score = _select_alpha(
                enriched, x, y, fold.tuning_train, fold.tuning_validation, config
            )
            candidates.append((score, feature_set, alpha))
            prediction = _fit_predict(
                enriched, x, y, baseline, fold.train, fold.evaluation, config.targets, alpha
            )
            metrics = regression_metrics(y.loc[fold.evaluation], prediction, config.targets)
            table = _walk_forward_metric_rows(
                metrics,
                model="residual_ridge_asutp_group",
                feature_set=feature_set,
                metadata=metadata,
                alpha=alpha,
                n_features=x.shape[1],
            )
            table["tuning_score"] = score
            metric_rows.append(table)

        score, selected_set, selected_alpha = min(candidates, key=lambda item: item[0])
        selected_x = prepared[selected_set]
        prediction = _fit_predict(
            enriched,
            selected_x,
            y,
            baseline,
            fold.train,
            fold.evaluation,
            config.targets,
            selected_alpha,
        )
        metrics = regression_metrics(y.loc[fold.evaluation], prediction, config.targets)
        table = _walk_forward_metric_rows(
            metrics,
            model="residual_ridge_asutp_group",
            feature_set="nested_selected",
            metadata=metadata,
            alpha=selected_alpha,
            n_features=selected_x.shape[1],
        )
        table["selected_feature_set"] = selected_set
        table["tuning_score"] = score
        metric_rows.append(table)
        selections.append(
            {
                "fold": fold.fold,
                "selected_feature_set": selected_set,
                "selected_alpha": selected_alpha,
                "tuning_score": score,
            }
        )

    metrics = pd.concat(metric_rows, ignore_index=True)
    comparison = summarize_asutp_vs_base(metrics)
    return metrics, comparison, pd.DataFrame(selections)


def summarize_asutp_vs_base(metrics: pd.DataFrame) -> pd.DataFrame:
    reference = metrics[metrics["feature_set"] == "v1_asutp_subset"][["fold", "target", "mae", "rmse"]].rename(
        columns={"mae": "base_mae", "rmse": "base_rmse"}
    )
    joined = metrics.merge(reference, on=["fold", "target"], how="inner", validate="many_to_one")
    joined["mae_delta_vs_base"] = joined["mae"] - joined["base_mae"]
    rows = []
    for (feature_set, target), group in joined.groupby(["feature_set", "target"], sort=False):
        weights = group["n"].to_numpy(dtype=float)
        rmse = float(np.sqrt(np.average(group["rmse"] ** 2, weights=weights)))
        base_rmse = float(np.sqrt(np.average(group["base_rmse"] ** 2, weights=weights)))
        rows.append(
            {
                "feature_set": feature_set,
                "target": target,
                "folds": int(group["fold"].nunique()),
                "folds_won_mae": int((group["mae_delta_vs_base"] < -1e-12).sum()),
                "weighted_mae": float(np.average(group["mae"], weights=weights)),
                "base_weighted_mae": float(np.average(group["base_mae"], weights=weights)),
                "mae_delta_vs_base": float(np.average(group["mae_delta_vs_base"], weights=weights)),
                "weighted_rmse": rmse,
                "rmse_delta_vs_base": rmse - base_rmse,
                "last_fold_mae_delta": float(group.loc[group["fold"].idxmax(), "mae_delta_vs_base"]),
            }
        )
    return pd.DataFrame(rows)


def asutp_availability_report(df: pd.DataFrame) -> pd.DataFrame:
    rows = []
    for prefix in PROCESS_PREFIXES:
        raw_columns = [column for column in df.columns if column.startswith(prefix + "_")]
        rows.append(
            {
                "group": prefix,
                "exported_turnover_means": len(raw_columns),
                "fixed_windows_30_60_120_available": False,
                "raw_min_max_available": False,
                "out_of_normal_share_available": False,
                "jump_count_available": False,
            }
        )
    return pd.DataFrame(rows)


def render_asutp_summary(
    comparison: pd.DataFrame,
    selections: pd.DataFrame,
    availability: pd.DataFrame,
) -> str:
    mean = comparison[comparison["target"] == "mean"].sort_values("mae_delta_vs_base")
    nested = mean[mean["feature_set"] == "nested_selected"].iloc[0]
    accepted = bool(
        nested["mae_delta_vs_base"] < 0
        and nested["rmse_delta_vs_base"] <= 0
        and nested["folds_won_mae"] >= 4
        and nested["last_fold_mae_delta"] < 0
    )
    conclusion = (
        "Доступные агрегаты АСУ ТП проходят предварительный порог."
        if accepted
        else "Доступные агрегаты АСУ ТП не проходят gate и не включаются в итоговую модель."
    )
    return "\n".join(
        [
            "# Этап 6. Данные АСУ ТП",
            "",
            "C# использует только записи до `DateBeg` и экспортирует средние по объёмным оборотам. Фиксированные окна 30/60/120 минут и сырые точки в текущей выгрузке отсутствуют.",
            "",
            "## Доступность требуемых статистик",
            "",
            markdown_table(availability),
            "",
            "Min/max/std/trend ниже рассчитываются между средними оборотов, а не внутри сырого временного ряда. Долю вне нормы и число скачков восстановить нельзя.",
            "",
            "## Поэтапный ablation групп",
            "",
            markdown_table(mean),
            "",
            "## Выбор внутри fold",
            "",
            markdown_table(selections),
            "",
            "## Вывод",
            "",
            conclusion,
            "",
            "Для полноценной проверки 30/60/120 минут требуется отдельный pre-DateBeg экспорт из `AvgFurnancesData` с mean/min/max/std/slope/out-of-range/jump-count. До появления такого датасета C# не изменяется.",
            "",
        ]
    )
