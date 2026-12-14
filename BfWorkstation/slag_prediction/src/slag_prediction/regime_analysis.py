from __future__ import annotations

import numpy as np
import pandas as pd

from .advanced_models import CandidateSpec, ResidualCorrectionModel, build_estimator
from .config import ProjectConfig
from .data_loader import safe_numeric_frame
from .experiments import markdown_table
from .feature_groups import add_derived_features, burden_oxide_columns
from .metrics import regression_metrics
from .models import last_available_slag_prediction
from .physical_features import add_physical_features, candidate_feature_sets, prepare_feature_frame
from .validation import nested_expanding_walk_forward_splits


REGIME_FEATURES = [
    "is_after_long_stop",
    "is_large_burden_change",
    "missing_features_ratio",
    "out_of_range_features_ratio",
]


def run_regime_analysis(
    df: pd.DataFrame,
    component_predictions: pd.DataFrame,
    reference_predictions: pd.DataFrame,
    config: ProjectConfig,
) -> tuple[pd.DataFrame, pd.DataFrame, pd.DataFrame, pd.DataFrame, pd.DataFrame, pd.DataFrame]:
    enriched = add_physical_features(
        add_derived_features(df, config.delay_threshold_minutes, config.shutdown_threshold_minutes)
    )
    base_columns = candidate_feature_sets(enriched)["slag_burden_full"]
    base_x = prepare_feature_frame(enriched, base_columns)
    burden = safe_numeric_frame(enriched, burden_oxide_columns(enriched))
    y = safe_numeric_frame(enriched, config.targets)
    folds = nested_expanding_walk_forward_splits(
        enriched,
        n_splits=config.walk_forward.n_splits,
        min_train_fraction=config.walk_forward.min_train_fraction,
        tuning_fraction=config.walk_forward.tuning_fraction,
    )

    regime_rows = []
    candidate_rows = []
    for fold in folds:
        tuning_regime = build_fold_regime_features(
            enriched, base_x, burden, fold.tuning_train, config.shutdown_threshold_minutes
        )
        tuning_x = pd.concat([base_x, tuning_regime[REGIME_FEATURES]], axis=1)
        alpha = _select_alpha(
            enriched,
            tuning_x,
            y,
            fold.tuning_train,
            fold.tuning_validation,
            config,
        )
        outer_regime = build_fold_regime_features(
            enriched, base_x, burden, fold.train, config.shutdown_threshold_minutes
        )
        outer_x = pd.concat([base_x, outer_regime[REGIME_FEATURES]], axis=1)
        fallback = y.loc[fold.train].mean()
        baseline = last_available_slag_prediction(enriched, config.targets, fallback=fallback)
        residual = y.loc[fold.train] - baseline.loc[fold.train]
        model = ResidualCorrectionModel(
            build_estimator(CandidateSpec("ridge", {"alpha": alpha}), outer_x.shape[1], len(fold.train))
        ).fit(outer_x.loc[fold.train], residual, y.loc[fold.train])
        prediction = model.predict(outer_x.loc[fold.evaluation], baseline.loc[fold.evaluation])

        fold_regimes = outer_regime.loc[fold.evaluation].copy()
        fold_regimes.insert(0, "row_index", fold.evaluation)
        fold_regimes.insert(1, "fold", fold.fold)
        regime_rows.append(fold_regimes)
        for offset, row_index in enumerate(fold.evaluation):
            row = {"row_index": int(row_index), "fold": fold.fold, "selected_alpha": alpha}
            for position, target in enumerate(config.targets):
                row[f"actual_{target}"] = float(y.loc[row_index, target])
                row[f"prediction_{target}"] = float(prediction[offset, position])
            candidate_rows.append(row)

    regimes = pd.concat(regime_rows, ignore_index=True)
    regime_candidate_predictions = pd.DataFrame(candidate_rows)
    combined_predictions = _combine_predictions(
        component_predictions, reference_predictions, regime_candidate_predictions, config.targets
    )
    regime_metrics = calculate_regime_metrics(combined_predictions, regimes, config.targets)
    fold_regime_metrics = calculate_regime_metrics(combined_predictions, regimes, config.targets, by_fold=True)
    regime_counts = summarize_regime_counts(regimes)
    candidate_comparison = compare_regime_candidate_to_v1(combined_predictions, config.targets)
    return regimes, regime_counts, regime_metrics, fold_regime_metrics, candidate_comparison, combined_predictions


def build_fold_regime_features(
    df: pd.DataFrame,
    x: pd.DataFrame,
    burden: pd.DataFrame,
    reference_index: pd.Index,
    shutdown_threshold_minutes: int,
) -> pd.DataFrame:
    result = pd.DataFrame(index=df.index)
    interval = pd.to_numeric(df.get("interval_1"), errors="coerce")
    result["is_after_long_stop"] = (interval > shutdown_threshold_minutes).astype(float)
    result["missing_features_ratio"] = x.isna().mean(axis=1)

    low = x.loc[reference_index].quantile(0.005)
    high = x.loc[reference_index].quantile(0.995)
    available = x.notna()
    outside = x.lt(low, axis=1) | x.gt(high, axis=1)
    result["out_of_range_features_ratio"] = (
        (outside & available).sum(axis=1) / available.sum(axis=1).clip(lower=1)
    )

    burden_change = _burden_change_score(burden, reference_index)
    threshold = float(burden_change.loc[reference_index].quantile(0.95))
    result["burden_change_score"] = burden_change
    result["large_burden_change_threshold"] = threshold
    result["is_large_burden_change"] = (burden_change > threshold).astype(float)

    interval_columns = [column for column in ["interval_1", "interval_2", "interval_3"] if column in df]
    negative = df[interval_columns].apply(pd.to_numeric, errors="coerce").lt(0).any(axis=1)
    result["has_negative_interval"] = negative.astype(float)
    result["is_caution"] = (
        result["is_after_long_stop"].eq(1)
        | result["is_large_burden_change"].eq(1)
        | result["missing_features_ratio"].gt(0.20)
        | result["out_of_range_features_ratio"].gt(0.25)
        | negative
    ).astype(float)
    result["caution_reasons"] = result.apply(_caution_reasons, axis=1)
    result["regime"] = np.where(result["is_caution"].eq(1), "caution", "normal")
    return result


def _burden_change_score(burden: pd.DataFrame, reference_index: pd.Index) -> pd.Series:
    change = burden.diff().abs()
    scale = burden.loc[reference_index].quantile(0.75) - burden.loc[reference_index].quantile(0.25)
    scale = scale.where(scale > 1e-12, 1.0)
    return change.div(scale, axis=1).median(axis=1)


def _caution_reasons(row: pd.Series) -> str:
    reasons = []
    if row["is_after_long_stop"] == 1:
        reasons.append("after_long_stop")
    if row["is_large_burden_change"] == 1:
        reasons.append("large_burden_change")
    if row["missing_features_ratio"] > 0.20:
        reasons.append("many_missing_features")
    if row["out_of_range_features_ratio"] > 0.25:
        reasons.append("out_of_range_features")
    if row["has_negative_interval"] == 1:
        reasons.append("negative_interval_data_error")
    return ",".join(reasons)


def calculate_regime_metrics(
    predictions: pd.DataFrame,
    regimes: pd.DataFrame,
    targets: list[str],
    by_fold: bool = False,
) -> pd.DataFrame:
    merged = predictions.merge(regimes, on=["row_index", "fold"], how="inner", validate="one_to_one")
    masks = {
        "all": pd.Series(True, index=merged.index),
        "normal": merged["is_caution"].eq(0),
        "caution": merged["is_caution"].eq(1),
        "after_long_stop": merged["is_after_long_stop"].eq(1),
        "large_burden_change": merged["is_large_burden_change"].eq(1),
        "negative_interval_data_error": merged["has_negative_interval"].eq(1),
    }
    models = ["last_available_slag", "v1", "component_composite", "ridge_plus_regime"]
    rows = []
    folds = sorted(merged["fold"].unique()) if by_fold else [None]
    for fold in folds:
        fold_mask = merged["fold"].eq(fold) if fold is not None else pd.Series(True, index=merged.index)
        for regime, mask in masks.items():
            subset = merged[fold_mask & mask]
            if subset.empty:
                continue
            for model in models:
                target_metrics = []
                for target in targets:
                    metrics = regression_metrics(
                        subset[f"actual_{target}"].to_numpy().reshape(-1, 1),
                        subset[f"{model}_{target}"].to_numpy().reshape(-1, 1),
                        [target],
                    ).iloc[0]
                    rows.append(
                        {
                            "fold": fold if fold is not None else "all",
                            "regime": regime,
                            "model": model,
                            **metrics.to_dict(),
                        }
                    )
                    target_metrics.append(metrics)
                target_frame = pd.DataFrame(target_metrics)
                rows.append(
                    {
                        "fold": fold if fold is not None else "all",
                        "regime": regime,
                        "model": model,
                        "target": "mean",
                        "mae": float(target_frame["mae"].mean()),
                        "rmse": float(target_frame["rmse"].mean()),
                        "r2": float(target_frame["r2"].mean()),
                        "n": int(target_frame["n"].min()),
                    }
                )
    return pd.DataFrame(rows)


def summarize_regime_counts(regimes: pd.DataFrame) -> pd.DataFrame:
    return pd.DataFrame(
        [
            {"regime": "all", "rows": len(regimes), "rate": 1.0},
            {"regime": "normal", "rows": int(regimes["is_caution"].eq(0).sum()), "rate": float(regimes["is_caution"].eq(0).mean())},
            {"regime": "caution", "rows": int(regimes["is_caution"].eq(1).sum()), "rate": float(regimes["is_caution"].eq(1).mean())},
            {"regime": "after_long_stop", "rows": int(regimes["is_after_long_stop"].eq(1).sum()), "rate": float(regimes["is_after_long_stop"].eq(1).mean())},
            {"regime": "large_burden_change", "rows": int(regimes["is_large_burden_change"].eq(1).sum()), "rate": float(regimes["is_large_burden_change"].eq(1).mean())},
            {"regime": "negative_interval_data_error", "rows": int(regimes["has_negative_interval"].eq(1).sum()), "rate": float(regimes["has_negative_interval"].eq(1).mean())},
        ]
    )


def compare_regime_candidate_to_v1(predictions: pd.DataFrame, targets: list[str]) -> pd.DataFrame:
    rows = []
    for fold, group in predictions.groupby("fold", sort=True):
        for model in ["v1", "ridge_plus_regime"]:
            metrics = regression_metrics(
                group[[f"actual_{target}" for target in targets]],
                group[[f"{model}_{target}" for target in targets]],
                targets,
            )
            rows.append(
                {
                    "fold": fold,
                    "model": model,
                    "mae": float(metrics["mae"].mean()),
                    "rmse": float(metrics["rmse"].mean()),
                    "n": int(metrics["n"].min()),
                }
            )
    frame = pd.DataFrame(rows)
    reference = frame[frame["model"] == "v1"][["fold", "mae", "rmse"]].rename(
        columns={"mae": "v1_mae", "rmse": "v1_rmse"}
    )
    candidate = frame[frame["model"] == "ridge_plus_regime"].merge(reference, on="fold")
    weights = candidate["n"].to_numpy(dtype=float)
    rmse = float(np.sqrt(np.average(candidate["rmse"] ** 2, weights=weights)))
    v1_rmse = float(np.sqrt(np.average(candidate["v1_rmse"] ** 2, weights=weights)))
    return pd.DataFrame(
        [
            {
                "model": "ridge_plus_regime",
                "folds_won_mae": int((candidate["mae"] < candidate["v1_mae"] - 1e-12).sum()),
                "folds": len(candidate),
                "weighted_mae": float(np.average(candidate["mae"], weights=weights)),
                "v1_weighted_mae": float(np.average(candidate["v1_mae"], weights=weights)),
                "mae_delta_vs_v1": float(np.average(candidate["mae"] - candidate["v1_mae"], weights=weights)),
                "weighted_rmse": rmse,
                "rmse_delta_vs_v1": rmse - v1_rmse,
                "last_fold_mae_delta": float(candidate.sort_values("fold").iloc[-1]["mae"] - candidate.sort_values("fold").iloc[-1]["v1_mae"]),
            }
        ]
    )


def render_regime_summary(
    counts: pd.DataFrame,
    metrics: pd.DataFrame,
    candidate_comparison: pd.DataFrame,
) -> str:
    mean = metrics[metrics["target"] == "mean"].copy()
    display = mean[mean["model"].isin(["v1", "component_composite", "ridge_plus_regime"])][
        ["regime", "model", "mae", "rmse", "n"]
    ]
    data_errors = int(counts.loc[counts["regime"] == "negative_interval_data_error", "rows"].iloc[0])
    conclusion = (
        "Режимные признаки проходят предварительный порог и переходят в итоговый gate."
        if candidate_comparison.iloc[0]["mae_delta_vs_v1"] < 0
        and candidate_comparison.iloc[0]["rmse_delta_vs_v1"] <= 0
        and candidate_comparison.iloc[0]["folds_won_mae"] >= 4
        else "Добавление режимных признаков в Ridge не даёт устойчивого прироста; они сохраняются для диагностики и статуса caution."
    )
    return "\n".join(
        [
            "# Этап 4. Особые режимы",
            "",
            "Порог резкого изменения загрузки и границы признаков рассчитываются отдельно только по train каждого fold.",
            "",
            "## Покрытие режимов",
            "",
            markdown_table(counts),
            "",
            f"Строки с отрицательными интервалами ({data_errors}) классифицируются как ошибки данных и получают caution; они не удалены из общей метрики.",
            "",
            "## Метрики по режимам",
            "",
            markdown_table(display),
            "",
            "## Ablation режимных признаков",
            "",
            markdown_table(candidate_comparison),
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
) -> float:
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
            best_score = score
            best_alpha = alpha
    return best_alpha


def _combine_predictions(
    component: pd.DataFrame,
    reference: pd.DataFrame,
    regime_candidate: pd.DataFrame,
    targets: list[str],
) -> pd.DataFrame:
    component_wide = component.pivot_table(
        index=["row_index", "fold"],
        columns="target",
        values=["actual", "last_available_slag", "component_composite"],
        aggfunc="first",
    )
    component_wide.columns = [f"{kind}_{target}" for kind, target in component_wide.columns]
    component_wide = component_wide.reset_index()
    v1 = reference[
        (reference["model"] == "residual_ridge") & (reference["feature_set"] == "slag_burden_full")
    ][["row_index", "fold", *[f"prediction_{target}" for target in targets]]].copy()
    v1 = v1.rename(columns={f"prediction_{target}": f"v1_{target}" for target in targets})
    regime = regime_candidate[
        ["row_index", "fold", *[f"prediction_{target}" for target in targets]]
    ].rename(columns={f"prediction_{target}": f"ridge_plus_regime_{target}" for target in targets})
    result = component_wide.merge(v1, on=["row_index", "fold"], validate="one_to_one")
    return result.merge(regime, on=["row_index", "fold"], validate="one_to_one")
