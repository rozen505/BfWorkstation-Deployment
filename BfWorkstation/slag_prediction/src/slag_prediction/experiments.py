from __future__ import annotations

from pathlib import Path

import numpy as np
import pandas as pd

from .config import ProjectConfig
from .data_loader import safe_numeric_frame
from .feature_groups import add_derived_features, apply_lag_availability, available_feature_sets
from .metrics import mean_row, regression_metrics, summarize_metric_table
from .models import (
    StandardizedRidge,
    TrainMeanBaseline,
    last_available_slag_prediction,
    previous_three_mean_prediction,
)
from .validation import nested_expanding_walk_forward_splits, time_holdout_split


WIN_TOLERANCE = 1e-12


def run_baselines(df: pd.DataFrame, config: ProjectConfig) -> pd.DataFrame:
    split = time_holdout_split(
        df,
        config.split.train_fraction,
        config.split.validation_fraction,
        config.split.test_fraction,
    )
    targets = config.targets
    y = safe_numeric_frame(df, targets)

    rows = []
    mean_model = TrainMeanBaseline().fit(y.loc[split.train])
    for split_name, index in [("validation", split.validation), ("test", split.test)]:
        pred = mean_model.predict(len(index))
        metrics = regression_metrics(y.loc[index], pred, targets)
        rows.append(summarize_metric_table(metrics, "train_mean", split_name, "target_only"))
        rows.append(pd.DataFrame([mean_row(metrics, "train_mean", split_name, "target_only")]))

    for split_name, train_index, index in [
        ("validation", split.train, split.validation),
        ("test", split.train.union(split.validation), split.test),
    ]:
        fallback = y.loc[train_index].mean()
        for name, pred_frame in [
            ("last_available_slag", last_available_slag_prediction(df, targets, fallback=fallback)),
            ("previous_three_mean", previous_three_mean_prediction(df, targets, fallback=fallback)),
        ]:
            metrics = regression_metrics(y.loc[index], pred_frame.loc[index], targets)
            rows.append(summarize_metric_table(metrics, name, split_name, "slag_history_direct"))
            rows.append(pd.DataFrame([mean_row(metrics, name, split_name, "slag_history_direct")]))

    return pd.concat(rows, ignore_index=True)


def run_ridge_ablation(df: pd.DataFrame, config: ProjectConfig, include_process: bool = False) -> pd.DataFrame:
    enriched = add_derived_features(df, config.delay_threshold_minutes, config.shutdown_threshold_minutes)
    split = time_holdout_split(
        enriched,
        config.split.train_fraction,
        config.split.validation_fraction,
        config.split.test_fraction,
    )
    targets = config.targets
    y = safe_numeric_frame(enriched, targets)
    feature_sets = available_feature_sets(enriched, include_process=include_process)

    rows = []
    for feature_set, columns in feature_sets.items():
        if not columns:
            continue
        x = apply_lag_availability(enriched, safe_numeric_frame(enriched, columns))
        best_alpha = select_ridge_alpha(x.loc[split.train], y.loc[split.train], x.loc[split.validation], y.loc[split.validation], config.ridge_alphas, targets)

        for split_name, train_index, eval_index in [
            ("validation", split.train, split.validation),
            ("test", split.train.union(split.validation), split.test),
        ]:
            model = StandardizedRidge(alpha=best_alpha)
            model.fit(x.loc[train_index], y.loc[train_index])
            pred = model.predict(x.loc[eval_index])
            metrics = regression_metrics(y.loc[eval_index], pred, targets)
            table = summarize_metric_table(metrics, f"ridge_alpha_{best_alpha:g}", split_name, feature_set)
            table.insert(3, "n_features", len(columns))
            rows.append(table)
            mean = mean_row(metrics, f"ridge_alpha_{best_alpha:g}", split_name, feature_set)
            mean["n_features"] = len(columns)
            rows.append(pd.DataFrame([mean]))

    return pd.concat(rows, ignore_index=True) if rows else pd.DataFrame()


def select_ridge_alpha(
    x_train: pd.DataFrame,
    y_train: pd.DataFrame,
    x_validation: pd.DataFrame,
    y_validation: pd.DataFrame,
    alphas: list[float],
    targets: list[str],
) -> float:
    best_alpha = alphas[0]
    best_score = np.inf
    for alpha in alphas:
        model = StandardizedRidge(alpha=alpha).fit(x_train, y_train)
        pred = model.predict(x_validation)
        metrics = regression_metrics(y_validation, pred, targets)
        score = float(metrics["rmse"].mean())
        if score < best_score:
            best_score = score
            best_alpha = alpha
    return best_alpha


def run_walk_forward(
    df: pd.DataFrame,
    config: ProjectConfig,
    include_process: bool = False,
) -> tuple[pd.DataFrame, pd.DataFrame, pd.DataFrame]:
    enriched = add_derived_features(df, config.delay_threshold_minutes, config.shutdown_threshold_minutes)
    folds = nested_expanding_walk_forward_splits(
        enriched,
        n_splits=config.walk_forward.n_splits,
        min_train_fraction=config.walk_forward.min_train_fraction,
        tuning_fraction=config.walk_forward.tuning_fraction,
    )
    targets = config.targets
    y = safe_numeric_frame(enriched, targets)
    feature_sets = available_feature_sets(enriched, include_process=include_process)
    prepared_features = {
        name: apply_lag_availability(enriched, safe_numeric_frame(enriched, columns))
        for name, columns in feature_sets.items()
        if columns
    }

    rows: list[pd.DataFrame] = []
    for fold in folds:
        metadata = _fold_metadata(enriched, fold, config.time_column)
        fallback = y.loc[fold.train].mean()

        mean_model = TrainMeanBaseline().fit(y.loc[fold.train])
        mean_pred = mean_model.predict(len(fold.evaluation))
        rows.append(
            _walk_forward_metric_rows(
                regression_metrics(y.loc[fold.evaluation], mean_pred, targets),
                model="train_mean",
                feature_set="target_only",
                metadata=metadata,
            )
        )

        for name, pred_frame in [
            ("last_available_slag", last_available_slag_prediction(enriched, targets, fallback=fallback)),
            ("previous_three_mean", previous_three_mean_prediction(enriched, targets, fallback=fallback)),
        ]:
            rows.append(
                _walk_forward_metric_rows(
                    regression_metrics(y.loc[fold.evaluation], pred_frame.loc[fold.evaluation], targets),
                    model=name,
                    feature_set="slag_history_direct",
                    metadata=metadata,
                )
            )

        for feature_set, x in prepared_features.items():
            alpha = select_ridge_alpha(
                x.loc[fold.tuning_train],
                y.loc[fold.tuning_train],
                x.loc[fold.tuning_validation],
                y.loc[fold.tuning_validation],
                config.ridge_alphas,
                targets,
            )
            model = StandardizedRidge(alpha=alpha).fit(x.loc[fold.train], y.loc[fold.train])
            pred = model.predict(x.loc[fold.evaluation])
            rows.append(
                _walk_forward_metric_rows(
                    regression_metrics(y.loc[fold.evaluation], pred, targets),
                    model="ridge",
                    feature_set=feature_set,
                    metadata=metadata,
                    alpha=alpha,
                    n_features=x.shape[1],
                )
            )

    metrics = pd.concat(rows, ignore_index=True) if rows else pd.DataFrame()
    comparison = summarize_walk_forward_comparison(metrics)
    drift = last_fold_drift_profile(enriched, folds[-1], prepared_features, targets) if folds else pd.DataFrame()
    return metrics, comparison, drift


def _fold_metadata(df: pd.DataFrame, fold: object, time_column: str) -> dict[str, object]:
    evaluation = fold.evaluation
    train = fold.train
    return {
        "fold": fold.fold,
        "n_train": len(train),
        "n_evaluation": len(evaluation),
        "train_start": _date_label(df.loc[train, time_column].min()),
        "train_end": _date_label(df.loc[train, time_column].max()),
        "evaluation_start": _date_label(df.loc[evaluation, time_column].min()),
        "evaluation_end": _date_label(df.loc[evaluation, time_column].max()),
    }


def _date_label(value: object) -> str:
    if pd.isna(value):
        return ""
    if isinstance(value, pd.Timestamp):
        return value.isoformat()
    return str(value)


def _walk_forward_metric_rows(
    metrics: pd.DataFrame,
    model: str,
    feature_set: str,
    metadata: dict[str, object],
    alpha: float | None = None,
    n_features: int | None = None,
) -> pd.DataFrame:
    result = pd.concat(
        [
            summarize_metric_table(metrics, model, "walk_forward", feature_set),
            pd.DataFrame([mean_row(metrics, model, "walk_forward", feature_set)]),
        ],
        ignore_index=True,
    )
    result["alpha"] = alpha
    result["n_features"] = n_features
    for column, value in metadata.items():
        result[column] = value
    return result


def summarize_walk_forward_comparison(metrics: pd.DataFrame) -> pd.DataFrame:
    if metrics.empty:
        return pd.DataFrame()
    baseline = metrics[metrics["model"] == "last_available_slag"][
        ["fold", "target", "mae", "rmse"]
    ].rename(columns={"mae": "baseline_mae", "rmse": "baseline_rmse"})
    candidates = metrics[metrics["model"] != "last_available_slag"].merge(
        baseline,
        on=["fold", "target"],
        how="inner",
        validate="many_to_one",
    )
    candidates["mae_delta_vs_last"] = candidates["mae"] - candidates["baseline_mae"]
    candidates["rmse_delta_vs_last"] = candidates["rmse"] - candidates["baseline_rmse"]

    rows = []
    for (model, feature_set, target), group in candidates.groupby(
        ["model", "feature_set", "target"], sort=False
    ):
        weights = group["n"].to_numpy(dtype=float)
        alpha_values = sorted(group["alpha"].dropna().unique().tolist())
        mae_wins = group["mae_delta_vs_last"] < -WIN_TOLERANCE
        rows.append(
            {
                "model": model,
                "feature_set": feature_set,
                "target": target,
                "folds": int(group["fold"].nunique()),
                "folds_won_mae": int(mae_wins.sum()),
                "win_rate_mae": float(mae_wins.mean()),
                "weighted_mae": float(np.average(group["mae"], weights=weights)),
                "baseline_weighted_mae": float(np.average(group["baseline_mae"], weights=weights)),
                "mae_delta_vs_last": float(np.average(group["mae_delta_vs_last"], weights=weights)),
                "weighted_rmse": float(np.sqrt(np.average(group["rmse"] ** 2, weights=weights))),
                "baseline_weighted_rmse": float(np.sqrt(np.average(group["baseline_rmse"] ** 2, weights=weights))),
                "rmse_delta_vs_last": float(
                    np.sqrt(np.average(group["rmse"] ** 2, weights=weights))
                    - np.sqrt(np.average(group["baseline_rmse"] ** 2, weights=weights))
                ),
                "mean_r2": float(group["r2"].mean()),
                "selected_alphas": ",".join(f"{value:g}" for value in alpha_values),
                "n": int(group["n"].sum()),
            }
        )
    return pd.DataFrame(rows)


def last_fold_drift_profile(
    df: pd.DataFrame,
    fold: object,
    prepared_features: dict[str, pd.DataFrame],
    targets: list[str],
) -> pd.DataFrame:
    feature_columns = sorted({column for frame in prepared_features.values() for column in frame.columns})
    feature_frame = pd.concat(prepared_features.values(), axis=1)
    feature_frame = feature_frame.loc[:, ~feature_frame.columns.duplicated()]
    frames = [("target", safe_numeric_frame(df, targets)), ("feature", feature_frame[feature_columns])]
    rows = []
    for role, frame in frames:
        for column in frame.columns:
            train = pd.to_numeric(frame.loc[fold.train, column], errors="coerce")
            evaluation = pd.to_numeric(frame.loc[fold.evaluation, column], errors="coerce")
            train_finite = train[np.isfinite(train)]
            eval_finite = evaluation[np.isfinite(evaluation)]
            train_iqr = float(train_finite.quantile(0.75) - train_finite.quantile(0.25)) if len(train_finite) else np.nan
            median_shift = (
                float((eval_finite.median() - train_finite.median()) / train_iqr)
                if len(train_finite) and len(eval_finite) and train_iqr > 0
                else np.nan
            )
            constant_changed = _constant_distribution_changed(train_finite, eval_finite)
            rows.append(
                {
                    "fold": fold.fold,
                    "role": role,
                    "column": column,
                    "train_missing_rate": float(train.isna().mean()),
                    "evaluation_missing_rate": float(evaluation.isna().mean()),
                    "missing_rate_delta": float(evaluation.isna().mean() - train.isna().mean()),
                    "train_mean": float(train_finite.mean()) if len(train_finite) else np.nan,
                    "evaluation_mean": float(eval_finite.mean()) if len(eval_finite) else np.nan,
                    "train_median": float(train_finite.median()) if len(train_finite) else np.nan,
                    "evaluation_median": float(eval_finite.median()) if len(eval_finite) else np.nan,
                    "median_shift_iqr": median_shift,
                    "psi": _population_stability_index(train_finite, eval_finite),
                    "constant_changed": constant_changed,
                }
            )
    result = pd.DataFrame(rows)
    if not result.empty:
        result["drift_rank"] = (
            result["psi"].fillna(0)
            + result["median_shift_iqr"].abs().clip(upper=10).fillna(0) / 10
            + result["missing_rate_delta"].abs()
            + result["constant_changed"].astype(float)
        )
        result = result.sort_values("drift_rank", ascending=False).reset_index(drop=True)
    return result


def _population_stability_index(train: pd.Series, evaluation: pd.Series) -> float:
    if len(train) == 0 or len(evaluation) == 0 or train.nunique() < 2:
        return np.nan
    interior = np.unique(np.quantile(train.to_numpy(dtype=float), np.linspace(0.1, 0.9, 9)))
    edges = np.concatenate(([-np.inf], interior, [np.inf]))
    train_counts = np.histogram(train, bins=edges)[0].astype(float)
    eval_counts = np.histogram(evaluation, bins=edges)[0].astype(float)
    epsilon = 1e-6
    train_share = np.clip(train_counts / train_counts.sum(), epsilon, None)
    eval_share = np.clip(eval_counts / eval_counts.sum(), epsilon, None)
    return float(np.sum((eval_share - train_share) * np.log(eval_share / train_share)))


def _constant_distribution_changed(train: pd.Series, evaluation: pd.Series) -> bool:
    if len(train) == 0 or len(evaluation) == 0 or train.nunique() > 1:
        return False
    return not bool(np.isclose(evaluation.to_numpy(dtype=float), float(train.iloc[0])).all())


def write_experiment_outputs(
    baseline_metrics: pd.DataFrame,
    ridge_metrics: pd.DataFrame,
    walk_forward_metrics: pd.DataFrame,
    walk_forward_comparison: pd.DataFrame,
    drift_profile: pd.DataFrame,
    output_dir: str | Path,
) -> dict[str, Path]:
    output = Path(output_dir)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)

    baseline_path = tables / "baseline_metrics.csv"
    ridge_path = tables / "ridge_ablation_metrics.csv"
    walk_forward_path = tables / "walk_forward_metrics.csv"
    comparison_path = tables / "walk_forward_comparison.csv"
    drift_path = tables / "last_fold_drift.csv"
    summary_path = output / "experiment_summary.md"

    baseline_metrics.to_csv(baseline_path, index=False, encoding="utf-8-sig")
    ridge_metrics.to_csv(ridge_path, index=False, encoding="utf-8-sig")
    walk_forward_metrics.to_csv(walk_forward_path, index=False, encoding="utf-8-sig")
    walk_forward_comparison.to_csv(comparison_path, index=False, encoding="utf-8-sig")
    drift_profile.to_csv(drift_path, index=False, encoding="utf-8-sig")
    summary_path.write_text(
        render_experiment_summary(
            baseline_metrics,
            ridge_metrics,
            walk_forward_comparison,
            drift_profile,
        ),
        encoding="utf-8",
    )

    return {
        "baseline_metrics": baseline_path,
        "ridge_metrics": ridge_path,
        "walk_forward_metrics": walk_forward_path,
        "walk_forward_comparison": comparison_path,
        "last_fold_drift": drift_path,
        "summary": summary_path,
    }


def render_experiment_summary(
    baseline_metrics: pd.DataFrame,
    ridge_metrics: pd.DataFrame,
    walk_forward_comparison: pd.DataFrame,
    drift_profile: pd.DataFrame,
) -> str:
    lines = [
        "# Experiment Summary",
        "",
        "## Validation Method",
        "",
        "- Chronological split: 60% train, 20% validation, 20% test.",
        "- Ridge alpha is selected on validation, then test is evaluated on the final future block.",
        "- Current targets, `sum_major`, `sum_minor`, and current `Si` are not used as model inputs.",
        "",
        "## Baselines",
        "",
        mean_table_markdown(baseline_metrics),
        "",
        "## Ridge Ablation",
        "",
        mean_table_markdown(ridge_metrics),
        "",
        "## Walk-forward Stability",
        "",
        "Each evaluation fold is later than all rows used for training and alpha selection.",
        "Negative MAE/RMSE deltas mean an improvement over `last_available_slag`.",
        "",
        walk_forward_summary_markdown(walk_forward_comparison),
        "",
        "## Last-fold Drift",
        "",
        "The table lists the ten columns with the strongest combined distribution, median, or missingness shift.",
        "PSI is descriptive here; it is not treated as a universal pass/fail threshold.",
        "",
        drift_summary_markdown(drift_profile),
        "",
        "## Reading Guide",
        "",
        "- Compare every Ridge row against `last_available_slag` on the test split.",
        "- A feature group is useful only if it improves MAE/RMSE and not only R2.",
        "- A small or unstable improvement is a signal for more validation, not a production conclusion.",
        "- Prefer models with a negative weighted delta and wins in most walk-forward folds.",
        "",
    ]
    return "\n".join(lines)


def walk_forward_summary_markdown(comparison: pd.DataFrame) -> str:
    if comparison.empty:
        return "No walk-forward metrics generated."
    subset = comparison[comparison["target"] == "mean"].copy()
    columns = [
        "model",
        "feature_set",
        "folds_won_mae",
        "folds",
        "win_rate_mae",
        "weighted_mae",
        "mae_delta_vs_last",
        "weighted_rmse",
        "rmse_delta_vs_last",
        "selected_alphas",
    ]
    return markdown_table(subset[columns].sort_values("mae_delta_vs_last"))


def drift_summary_markdown(drift_profile: pd.DataFrame) -> str:
    if drift_profile.empty:
        return "No drift profile generated."
    columns = [
        "role",
        "column",
        "missing_rate_delta",
        "median_shift_iqr",
        "psi",
        "constant_changed",
    ]
    return markdown_table(drift_profile.head(10)[columns])


def mean_table_markdown(metrics: pd.DataFrame) -> str:
    if metrics.empty:
        return "No metrics generated."
    subset = metrics[metrics["target"] == "mean"].copy()
    if subset.empty:
        return "No mean rows generated."
    columns = [col for col in ["model", "split", "feature_set", "n_features", "mae", "rmse", "r2", "n"] if col in subset.columns]
    subset = subset[columns].sort_values([col for col in ["split", "r2"] if col in subset.columns], ascending=[True, False] if "r2" in subset.columns else True)
    return markdown_table(subset)


def markdown_table(df: pd.DataFrame) -> str:
    if df.empty:
        return "_No rows._"
    formatted = df.copy()
    for column in formatted.columns:
        if pd.api.types.is_float_dtype(formatted[column]):
            formatted[column] = formatted[column].map(lambda value: "" if pd.isna(value) else f"{value:.4f}")
    string_df = formatted.astype(str)
    columns = list(string_df.columns)
    header = "| " + " | ".join(columns) + " |"
    separator = "| " + " | ".join(["---"] * len(columns)) + " |"
    rows = ["| " + " | ".join(row) + " |" for row in string_df.to_numpy()]
    return "\n".join([header, separator, *rows])
