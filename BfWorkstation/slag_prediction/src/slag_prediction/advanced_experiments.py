from __future__ import annotations

import json
import warnings
from pathlib import Path

import numpy as np
import pandas as pd
from sklearn.exceptions import ConvergenceWarning

from .advanced_models import CandidateSpec, ResidualCorrectionModel, build_estimator, grouped_candidate_specs
from .config import ProjectConfig
from .data_loader import safe_numeric_frame
from .experiments import (
    _fold_metadata,
    _walk_forward_metric_rows,
    markdown_table,
    summarize_walk_forward_comparison,
)
from .feature_groups import add_derived_features
from .metrics import regression_metrics
from .models import last_available_slag_prediction
from .physical_features import add_physical_features, candidate_feature_sets, prepare_feature_frame
from .validation import nested_expanding_walk_forward_splits


def run_advanced_walk_forward(
    df: pd.DataFrame,
    config: ProjectConfig,
    include_process: bool = False,
) -> tuple[pd.DataFrame, pd.DataFrame, pd.DataFrame, pd.DataFrame, pd.DataFrame]:
    enriched = add_physical_features(
        add_derived_features(df, config.delay_threshold_minutes, config.shutdown_threshold_minutes)
    )
    folds = nested_expanding_walk_forward_splits(
        enriched,
        n_splits=config.walk_forward.n_splits,
        min_train_fraction=config.walk_forward.min_train_fraction,
        tuning_fraction=config.walk_forward.tuning_fraction,
    )
    targets = config.targets
    y = safe_numeric_frame(enriched, targets)
    feature_sets = candidate_feature_sets(enriched, include_process=include_process)
    prepared = {name: prepare_feature_frame(enriched, columns) for name, columns in feature_sets.items()}
    candidate_groups = grouped_candidate_specs()

    metric_rows: list[pd.DataFrame] = []
    prediction_rows: list[pd.DataFrame] = []
    selection_rows: list[dict[str, object]] = []

    for fold in folds:
        metadata = _fold_metadata(enriched, fold, config.time_column)
        outer_fallback = y.loc[fold.train].mean()
        outer_baseline = last_available_slag_prediction(enriched, targets, fallback=outer_fallback)
        baseline_metrics = regression_metrics(
            y.loc[fold.evaluation], outer_baseline.loc[fold.evaluation], targets
        )
        metric_rows.append(
            _walk_forward_metric_rows(
                baseline_metrics,
                model="last_available_slag",
                feature_set="slag_history_direct",
                metadata=metadata,
            )
        )

        for feature_set, x in prepared.items():
            for family, specs in candidate_groups.items():
                selected_spec, tuning_score = select_candidate_spec(
                    enriched,
                    x,
                    y,
                    fold.tuning_train,
                    fold.tuning_validation,
                    specs,
                    targets,
                )
                residual = y.loc[fold.train] - outer_baseline.loc[fold.train]
                model = ResidualCorrectionModel(
                    build_estimator(selected_spec, x.shape[1], len(fold.train))
                ).fit(x.loc[fold.train], residual, y.loc[fold.train])
                prediction = model.predict(
                    x.loc[fold.evaluation], outer_baseline.loc[fold.evaluation]
                )
                model_name = f"residual_{family}"
                metrics = regression_metrics(y.loc[fold.evaluation], prediction, targets)
                table = _walk_forward_metric_rows(
                    metrics,
                    model=model_name,
                    feature_set=feature_set,
                    metadata=metadata,
                    n_features=x.shape[1],
                )
                table["selected_params"] = json.dumps(selected_spec.params, sort_keys=True)
                table["tuning_score"] = tuning_score
                metric_rows.append(table)
                prediction_rows.append(
                    _prediction_frame(
                        enriched,
                        y,
                        outer_baseline,
                        prediction,
                        fold.evaluation,
                        targets,
                        fold.fold,
                        model_name,
                        feature_set,
                        selected_spec,
                    )
                )
                selection_rows.append(
                    {
                        "fold": fold.fold,
                        "model": model_name,
                        "feature_set": feature_set,
                        "selected_params": json.dumps(selected_spec.params, sort_keys=True),
                        "tuning_score": tuning_score,
                        "n_features": x.shape[1],
                    }
                )

    metrics = pd.concat(metric_rows, ignore_index=True) if metric_rows else pd.DataFrame()
    comparison = summarize_walk_forward_comparison(metrics)
    acceptance = build_acceptance_table(comparison)
    predictions = pd.concat(prediction_rows, ignore_index=True) if prediction_rows else pd.DataFrame()
    selections = pd.DataFrame(selection_rows)
    return metrics, comparison, acceptance, predictions, selections


def select_candidate_spec(
    df: pd.DataFrame,
    x: pd.DataFrame,
    y: pd.DataFrame,
    train_index: pd.Index,
    validation_index: pd.Index,
    specs: list[CandidateSpec],
    targets: list[str],
) -> tuple[CandidateSpec, float]:
    fallback = y.loc[train_index].mean()
    baseline = last_available_slag_prediction(df, targets, fallback=fallback)
    train_residual = y.loc[train_index] - baseline.loc[train_index]
    best_spec = specs[0]
    best_score = np.inf

    for spec in specs:
        estimator = build_estimator(spec, x.shape[1], len(train_index))
        model = ResidualCorrectionModel(estimator)
        try:
            with warnings.catch_warnings():
                warnings.simplefilter("ignore", category=ConvergenceWarning)
                model.fit(x.loc[train_index], train_residual, y.loc[train_index])
                prediction = model.predict(x.loc[validation_index], baseline.loc[validation_index])
        except (ValueError, np.linalg.LinAlgError, FloatingPointError):
            continue
        metrics = regression_metrics(y.loc[validation_index], prediction, targets)
        score = float(metrics["mae"].mean() + 0.25 * metrics["rmse"].mean())
        if np.isfinite(score) and score < best_score:
            best_score = score
            best_spec = spec

    if not np.isfinite(best_score):
        raise RuntimeError(f"No valid candidate in family {specs[0].family}")
    return best_spec, best_score


def build_acceptance_table(comparison: pd.DataFrame) -> pd.DataFrame:
    if comparison.empty:
        return pd.DataFrame()
    candidates = comparison[comparison["model"].str.startswith("residual_")].copy()
    mean_rows = candidates[candidates["target"] == "mean"].copy()
    rows = []
    for mean in mean_rows.itertuples(index=False):
        target_rows = candidates[
            (candidates["model"] == mean.model)
            & (candidates["feature_set"] == mean.feature_set)
            & (candidates["target"] != "mean")
        ]
        max_target_degradation = float(target_rows["mae_delta_vs_last"].max())
        targets_improved = int((target_rows["mae_delta_vs_last"] < 0).sum())
        accepted = bool(
            mean.mae_delta_vs_last < 0
            and mean.rmse_delta_vs_last <= 0
            and mean.folds_won_mae >= 3
            and max_target_degradation <= 0.05
        )
        rows.append(
            {
                "model": mean.model,
                "feature_set": mean.feature_set,
                "accepted": accepted,
                "folds_won_mae": mean.folds_won_mae,
                "folds": mean.folds,
                "weighted_mae": mean.weighted_mae,
                "baseline_weighted_mae": mean.baseline_weighted_mae,
                "mae_delta_vs_last": mean.mae_delta_vs_last,
                "weighted_rmse": mean.weighted_rmse,
                "rmse_delta_vs_last": mean.rmse_delta_vs_last,
                "targets_improved": targets_improved,
                "max_target_mae_degradation": max_target_degradation,
            }
        )
    return pd.DataFrame(rows).sort_values(
        ["accepted", "mae_delta_vs_last", "rmse_delta_vs_last"],
        ascending=[False, True, True],
    )


def write_advanced_outputs(
    metrics: pd.DataFrame,
    comparison: pd.DataFrame,
    acceptance: pd.DataFrame,
    predictions: pd.DataFrame,
    selections: pd.DataFrame,
    output_dir: str | Path,
) -> dict[str, Path]:
    output = Path(output_dir)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)
    paths = {
        "metrics": tables / "advanced_walk_forward_metrics.csv",
        "comparison": tables / "advanced_walk_forward_comparison.csv",
        "acceptance": tables / "model_acceptance.csv",
        "predictions": tables / "advanced_walk_forward_predictions.csv",
        "selections": tables / "advanced_model_selections.csv",
        "summary": output / "advanced_model_summary.md",
    }
    metrics.to_csv(paths["metrics"], index=False, encoding="utf-8-sig")
    comparison.to_csv(paths["comparison"], index=False, encoding="utf-8-sig")
    acceptance.to_csv(paths["acceptance"], index=False, encoding="utf-8-sig")
    predictions.to_csv(paths["predictions"], index=False, encoding="utf-8-sig")
    selections.to_csv(paths["selections"], index=False, encoding="utf-8-sig")
    paths["summary"].write_text(render_advanced_summary(acceptance, comparison), encoding="utf-8")
    return paths


def render_advanced_summary(acceptance: pd.DataFrame, comparison: pd.DataFrame) -> str:
    accepted = acceptance[acceptance["accepted"]] if not acceptance.empty else pd.DataFrame()
    status = "ACCEPTED CANDIDATE FOUND" if not accepted.empty else "NO CANDIDATE PASSED THE PRODUCTION GATE"
    columns = [
        "model",
        "feature_set",
        "accepted",
        "folds_won_mae",
        "folds",
        "weighted_mae",
        "mae_delta_vs_last",
        "weighted_rmse",
        "rmse_delta_vs_last",
        "targets_improved",
        "max_target_mae_degradation",
    ]
    per_target = comparison[
        comparison["model"].str.startswith("residual_") & comparison["target"].ne("mean")
    ].sort_values("mae_delta_vs_last")
    target_columns = [
        "model",
        "feature_set",
        "target",
        "folds_won_mae",
        "weighted_mae",
        "baseline_weighted_mae",
        "mae_delta_vs_last",
        "rmse_delta_vs_last",
    ]
    lines = [
        "# Advanced Model Summary",
        "",
        f"## Status: {status}",
        "",
        "A candidate passes only when it improves weighted MAE, does not worsen weighted RMSE, wins at least 3 of 5 future folds, and does not degrade any single target MAE by more than 0.05 percentage points.",
        "",
        "## Candidate Gate",
        "",
        markdown_table(acceptance[columns]) if not acceptance.empty else "No models evaluated.",
        "",
        "## Per-target Results",
        "",
        markdown_table(per_target[target_columns]) if not per_target.empty else "No target results.",
        "",
        "## Method",
        "",
        "- Models predict a correction to the last available slag analysis.",
        "- Hyperparameters are selected only on the historical tuning block inside each fold.",
        "- Correction and target limits are learned only from the fold training data.",
        "- Current targets, current `Si`, `sum_major`, and `sum_minor` are excluded.",
        "",
    ]
    return "\n".join(lines)


def _prediction_frame(
    df: pd.DataFrame,
    y: pd.DataFrame,
    baseline: pd.DataFrame,
    prediction: np.ndarray,
    index: pd.Index,
    targets: list[str],
    fold: int,
    model: str,
    feature_set: str,
    spec: CandidateSpec,
) -> pd.DataFrame:
    result = pd.DataFrame(
        {
            "row_index": index,
            "DateBeg": df.loc[index, "DateBeg"].astype(str).to_numpy(),
            "fold": fold,
            "model": model,
            "feature_set": feature_set,
            "selected_params": json.dumps(spec.params, sort_keys=True),
        }
    )
    for position, target in enumerate(targets):
        result[f"actual_{target}"] = y.loc[index, target].to_numpy()
        result[f"baseline_{target}"] = baseline.loc[index, target].to_numpy()
        result[f"prediction_{target}"] = prediction[:, position]
    return result
