from __future__ import annotations

import hashlib
import json
from dataclasses import dataclass
from pathlib import Path
from typing import Any

import numpy as np
import pandas as pd

from .advanced_models import CandidateSpec, ResidualCorrectionModel, build_estimator
from .cleaning_quality import build_cleaning_audit, fit_cleaning_thresholds
from .config import ProjectConfig
from .feature_groups import add_derived_features
from .history_features import add_extended_history_features, history_feature_groups
from .metrics import regression_metrics
from .models import last_available_slag_prediction
from .physical_features import add_physical_features, candidate_feature_sets, prepare_feature_frame
from .production import SlagPredictionBundle, fit_production_bundle
from .statistical_validation import paired_block_bootstrap
from .validation import nested_expanding_walk_forward_splits


@dataclass
class PreparedFurnace:
    label: str
    source_rows: int
    cleaned: pd.DataFrame
    audit: pd.DataFrame
    enriched: pd.DataFrame
    feature_columns: list[str]
    x: pd.DataFrame
    y: pd.DataFrame


@dataclass
class CrossFurnaceStudyResult:
    summary: dict[str, Any]
    dataset_profile: pd.DataFrame
    target_distribution: pd.DataFrame
    feature_drift: pd.DataFrame
    pooled_metrics: pd.DataFrame
    pooled_fold_metrics: pd.DataFrame
    pooled_tuning: pd.DataFrame
    pooled_predictions: pd.DataFrame
    pooled_bootstrap: pd.DataFrame
    transfer_metrics: pd.DataFrame
    transfer_predictions: pd.DataFrame
    current_model_metrics: pd.DataFrame
    current_model_predictions: pd.DataFrame
    experimental_bundle: SlagPredictionBundle


def run_cross_furnace_study(
    furnace_1: pd.DataFrame,
    furnace_2: pd.DataFrame,
    config: ProjectConfig,
    current_bundle: SlagPredictionBundle | None = None,
) -> CrossFurnaceStudyResult:
    if list(furnace_1.columns) != list(furnace_2.columns):
        only_1 = sorted(set(furnace_1.columns) - set(furnace_2.columns))
        only_2 = sorted(set(furnace_2.columns) - set(furnace_1.columns))
        raise ValueError(
            "Furnace schemas differ; "
            f"only furnace_1={only_1}, only furnace_2={only_2}"
        )

    prepared_1 = prepare_furnace(furnace_1, "furnace_1", config)
    prepared_2 = prepare_furnace(furnace_2, "furnace_2", config)
    common_features = [
        column for column in prepared_1.feature_columns if column in prepared_2.x.columns
    ]
    if len(common_features) != len(prepared_1.feature_columns):
        missing = sorted(set(prepared_1.feature_columns) - set(common_features))
        raise ValueError(f"Furnace 2 is missing prepared features: {missing}")
    prepared_1.x = prepared_1.x.reindex(columns=common_features)
    prepared_2.x = prepared_2.x.reindex(columns=common_features)

    fold_metric_frames: list[pd.DataFrame] = []
    prediction_frames: list[pd.DataFrame] = []
    tuning_frames: list[pd.DataFrame] = []
    for target, auxiliary in [(prepared_1, prepared_2), (prepared_2, prepared_1)]:
        fold_metrics, predictions, tuning = _pooled_walk_forward(
            target, auxiliary, config
        )
        fold_metric_frames.append(fold_metrics)
        prediction_frames.append(predictions)
        tuning_frames.append(tuning)

    pooled_fold_metrics = pd.concat(fold_metric_frames, ignore_index=True)
    pooled_predictions = pd.concat(prediction_frames, ignore_index=True)
    pooled_tuning = pd.concat(tuning_frames, ignore_index=True)
    pooled_metrics = _overall_from_pooled_predictions(
        pooled_predictions, config.targets
    )
    pooled_bootstrap = _pooled_bootstrap(pooled_predictions, config.targets)

    selected_alphas = {
        label: _global_local_alpha(pooled_tuning, label)
        for label in ("furnace_1", "furnace_2")
    }
    transfer_metric_frames: list[pd.DataFrame] = []
    transfer_prediction_frames: list[pd.DataFrame] = []
    for source, target in [(prepared_1, prepared_2), (prepared_2, prepared_1)]:
        metrics, predictions = _transfer_evaluation(
            source,
            target,
            config,
            selected_alphas[source.label],
        )
        transfer_metric_frames.append(metrics)
        transfer_prediction_frames.append(predictions)
    transfer_metrics = pd.concat(transfer_metric_frames, ignore_index=True)
    transfer_predictions = pd.concat(transfer_prediction_frames, ignore_index=True)
    if current_bundle is not None:
        current_model_metrics, current_model_predictions = _evaluate_saved_bundle(
            current_bundle, prepared_2, config
        )
    else:
        current_model_metrics = pd.DataFrame()
        current_model_predictions = pd.DataFrame()

    furnace_2_local = pooled_predictions[
        pooled_predictions["target_furnace"].eq("furnace_2")
    ]
    error_q80, error_q90 = _error_quantiles(
        furnace_2_local, "local_ridge", config.targets
    )
    experimental_bundle = fit_production_bundle(
        prepared_2.cleaned,
        targets=config.targets,
        feature_set="v1_plus_central",
        spec=CandidateSpec(
            "ridge", {"alpha": selected_alphas["furnace_2"]}
        ),
        error_q80=error_q80,
        error_q90=error_q90,
        delay_threshold_minutes=config.delay_threshold_minutes,
        shutdown_threshold_minutes=config.shutdown_threshold_minutes,
        version="slag-residual-ridge-furnace2-experimental",
        metadata={
            "operating_mode": "research_only",
            "furnace": "furnace_2",
            "cleaning_scope": "full_sample_retrospective",
            "validation_method": "nested expanding walk-forward",
        },
    )

    dataset_profile = pd.DataFrame(
        [_dataset_profile(prepared_1, config), _dataset_profile(prepared_2, config)]
    )
    target_distribution = _target_distribution(
        [prepared_1, prepared_2], config.targets
    )
    feature_drift = _feature_drift(prepared_1, prepared_2)
    summary = _summary(
        dataset_profile,
        pooled_metrics,
        transfer_metrics,
        selected_alphas,
        len(common_features),
        current_model_metrics,
        pooled_bootstrap,
    )
    return CrossFurnaceStudyResult(
        summary=summary,
        dataset_profile=dataset_profile,
        target_distribution=target_distribution,
        feature_drift=feature_drift,
        pooled_metrics=pooled_metrics,
        pooled_fold_metrics=pooled_fold_metrics,
        pooled_tuning=pooled_tuning,
        pooled_predictions=pooled_predictions,
        pooled_bootstrap=pooled_bootstrap,
        transfer_metrics=transfer_metrics,
        transfer_predictions=transfer_predictions,
        current_model_metrics=current_model_metrics,
        current_model_predictions=current_model_predictions,
        experimental_bundle=experimental_bundle,
    )


def prepare_furnace(
    frame: pd.DataFrame,
    label: str,
    config: ProjectConfig,
) -> PreparedFurnace:
    source = frame.copy()
    if "source_excel_row" not in source.columns:
        source["source_excel_row"] = np.arange(2, len(source) + 2)
    thresholds = fit_cleaning_thresholds(source)
    audit = build_cleaning_audit(source, thresholds)
    keep = ~audit["exclude_recommended"]
    cleaned = source.loc[keep.to_numpy()].copy().reset_index(drop=True)
    kept_audit = audit.loc[keep].reset_index(drop=True)
    cleaned["source_excel_row"] = kept_audit["source_excel_row"].to_numpy()
    enriched = add_extended_history_features(
        add_physical_features(
            add_derived_features(
                cleaned,
                config.delay_threshold_minutes,
                config.shutdown_threshold_minutes,
            )
        )
    )
    base_columns = candidate_feature_sets(enriched)["slag_burden_full"]
    central_columns = history_feature_groups(enriched)["central"]
    feature_columns = list(dict.fromkeys([*base_columns, *central_columns]))
    forbidden = set(config.targets) | set(config.forbidden_columns)
    leaked = sorted(forbidden.intersection(feature_columns))
    if leaked:
        raise ValueError(f"Forbidden current-output features reached the model: {leaked}")
    x = prepare_feature_frame(enriched, feature_columns)
    y = enriched[config.targets].apply(pd.to_numeric, errors="coerce")
    if y.isna().any().any():
        raise ValueError(f"{label}: cleaned targets still contain missing values")
    return PreparedFurnace(
        label=label,
        source_rows=len(source),
        cleaned=cleaned,
        audit=audit,
        enriched=enriched,
        feature_columns=feature_columns,
        x=x,
        y=y,
    )


def write_cross_furnace_outputs(
    result: CrossFurnaceStudyResult,
    output_dir: str | Path,
    furnace_1_path: str | Path,
    furnace_2_path: str | Path,
) -> dict[str, Path]:
    output = Path(output_dir)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)
    frames = {
        "dataset_profile": result.dataset_profile,
        "target_distribution": result.target_distribution,
        "feature_drift": result.feature_drift,
        "pooled_metrics": result.pooled_metrics,
        "pooled_fold_metrics": result.pooled_fold_metrics,
        "pooled_tuning": result.pooled_tuning,
        "pooled_predictions": result.pooled_predictions,
        "pooled_bootstrap": result.pooled_bootstrap,
        "transfer_metrics": result.transfer_metrics,
        "transfer_predictions": result.transfer_predictions,
        "current_model_metrics": result.current_model_metrics,
        "current_model_predictions": result.current_model_predictions,
    }
    paths: dict[str, Path] = {}
    for name, frame in frames.items():
        path = tables / f"{name}.csv"
        frame.to_csv(path, index=False, encoding="utf-8-sig")
        paths[name] = path

    model_path = output / "experimental_furnace_2_ridge.joblib"
    result.experimental_bundle.save(str(model_path))
    metadata_path = model_path.with_suffix(".metadata.json")
    metadata_path.write_text(
        json.dumps(result.experimental_bundle.metadata, ensure_ascii=False, indent=2),
        encoding="utf-8",
    )
    payload = {
        "summary": result.summary,
        "sources": {
            "furnace_1": _source_metadata(furnace_1_path),
            "furnace_2": _source_metadata(furnace_2_path),
        },
        "outputs": {name: str(path) for name, path in paths.items()},
        "experimental_model": str(model_path),
    }
    payload_path = output / "cross_furnace_payload.json"
    payload_path.write_text(
        json.dumps(payload, ensure_ascii=False, indent=2), encoding="utf-8"
    )
    summary_path = output / "SUMMARY.md"
    summary_path.write_text(_summary_markdown(result.summary), encoding="utf-8")
    paths.update(
        {
            "model": model_path,
            "metadata": metadata_path,
            "payload": payload_path,
            "summary": summary_path,
        }
    )
    return paths


def _pooled_walk_forward(
    target: PreparedFurnace,
    auxiliary: PreparedFurnace,
    config: ProjectConfig,
) -> tuple[pd.DataFrame, pd.DataFrame, pd.DataFrame]:
    folds = nested_expanding_walk_forward_splits(
        target.enriched,
        n_splits=config.walk_forward.n_splits,
        min_train_fraction=config.walk_forward.min_train_fraction,
        tuning_fraction=config.walk_forward.tuning_fraction,
    )
    metric_frames: list[pd.DataFrame] = []
    prediction_frames: list[pd.DataFrame] = []
    tuning_rows: list[dict[str, Any]] = []
    for fold in folds:
        local_alpha, local_rows = _tune_local_alpha(target, fold, config)
        pooled_alpha, pooled_rows = _tune_pooled_alpha(
            target, auxiliary, fold, config
        )
        tuning_rows.extend(local_rows)
        tuning_rows.extend(pooled_rows)

        train_fallback = target.y.loc[fold.train].mean()
        target_baseline = last_available_slag_prediction(
            target.enriched, config.targets, fallback=train_fallback
        )
        baseline_prediction = target_baseline.loc[fold.evaluation].to_numpy(dtype=float)
        local_prediction = _fit_predict(
            target.x.loc[fold.train],
            target.y.loc[fold.train],
            target_baseline.loc[fold.train],
            target.x.loc[fold.evaluation],
            target_baseline.loc[fold.evaluation],
            local_alpha,
        )

        train_end = pd.to_datetime(
            target.enriched.loc[fold.train, config.time_column]
        ).max()
        auxiliary_train = auxiliary.enriched.index[
            pd.to_datetime(auxiliary.enriched[config.time_column]).le(train_end)
        ]
        pooled_train_y = pd.concat(
            [target.y.loc[fold.train], auxiliary.y.loc[auxiliary_train]],
            ignore_index=True,
        )
        pooled_fallback = pooled_train_y.mean()
        target_pooled_baseline = last_available_slag_prediction(
            target.enriched, config.targets, fallback=pooled_fallback
        )
        auxiliary_baseline = last_available_slag_prediction(
            auxiliary.enriched, config.targets, fallback=pooled_fallback
        )
        pooled_x, pooled_y, pooled_baseline = _combine_training_data(
            target,
            fold.train,
            target_pooled_baseline,
            auxiliary,
            auxiliary_train,
            auxiliary_baseline,
        )
        evaluation_x = _with_furnace_indicator(
            target.x.loc[fold.evaluation], target.label
        )
        pooled_prediction = _fit_predict(
            pooled_x,
            pooled_y,
            pooled_baseline,
            evaluation_x,
            target_pooled_baseline.loc[fold.evaluation],
            pooled_alpha,
        )
        actual = target.y.loc[fold.evaluation].to_numpy(dtype=float)
        metadata = {
            "target_furnace": target.label,
            "auxiliary_furnace": auxiliary.label,
            "fold": fold.fold,
            "n_target_train": len(fold.train),
            "n_auxiliary_train": len(auxiliary_train),
            "n_evaluation": len(fold.evaluation),
            "evaluation_start": _date_text(
                target.enriched.loc[fold.evaluation, config.time_column].min()
            ),
            "evaluation_end": _date_text(
                target.enriched.loc[fold.evaluation, config.time_column].max()
            ),
        }
        metric_frames.extend(
            [
                _metric_rows(
                    actual,
                    baseline_prediction,
                    config.targets,
                    "last_available_slag",
                    metadata,
                    np.nan,
                ),
                _metric_rows(
                    actual,
                    local_prediction,
                    config.targets,
                    "local_ridge",
                    metadata,
                    local_alpha,
                ),
                _metric_rows(
                    actual,
                    pooled_prediction,
                    config.targets,
                    "pooled_ridge_with_furnace_indicator",
                    metadata,
                    pooled_alpha,
                ),
            ]
        )
        prediction_frames.append(
            _pooled_prediction_rows(
                target,
                fold.evaluation,
                fold.fold,
                actual,
                baseline_prediction,
                local_prediction,
                pooled_prediction,
                config.targets,
            )
        )
    return (
        pd.concat(metric_frames, ignore_index=True),
        pd.concat(prediction_frames, ignore_index=True),
        pd.DataFrame(tuning_rows),
    )


def _tune_local_alpha(
    target: PreparedFurnace,
    fold: Any,
    config: ProjectConfig,
) -> tuple[float, list[dict[str, Any]]]:
    fallback = target.y.loc[fold.tuning_train].mean()
    baseline = last_available_slag_prediction(
        target.enriched, config.targets, fallback=fallback
    )
    rows = []
    best_alpha = config.ridge_alphas[0]
    best_score = float("inf")
    for alpha in config.ridge_alphas:
        prediction = _fit_predict(
            target.x.loc[fold.tuning_train],
            target.y.loc[fold.tuning_train],
            baseline.loc[fold.tuning_train],
            target.x.loc[fold.tuning_validation],
            baseline.loc[fold.tuning_validation],
            alpha,
        )
        score = _selection_score(
            target.y.loc[fold.tuning_validation].to_numpy(dtype=float),
            prediction,
            config.targets,
        )
        rows.append(
            {
                "target_furnace": target.label,
                "fold": fold.fold,
                "training_scope": "local",
                "alpha": alpha,
                "tuning_score": score,
                "selected": False,
            }
        )
        if score < best_score:
            best_score = score
            best_alpha = alpha
    for row in rows:
        row["selected"] = row["alpha"] == best_alpha
    return float(best_alpha), rows


def _tune_pooled_alpha(
    target: PreparedFurnace,
    auxiliary: PreparedFurnace,
    fold: Any,
    config: ProjectConfig,
) -> tuple[float, list[dict[str, Any]]]:
    cutoff = pd.to_datetime(
        target.enriched.loc[fold.tuning_train, config.time_column]
    ).max()
    auxiliary_train = auxiliary.enriched.index[
        pd.to_datetime(auxiliary.enriched[config.time_column]).le(cutoff)
    ]
    pooled_y = pd.concat(
        [target.y.loc[fold.tuning_train], auxiliary.y.loc[auxiliary_train]],
        ignore_index=True,
    )
    fallback = pooled_y.mean()
    target_baseline = last_available_slag_prediction(
        target.enriched, config.targets, fallback=fallback
    )
    auxiliary_baseline = last_available_slag_prediction(
        auxiliary.enriched, config.targets, fallback=fallback
    )
    train_x, train_y, train_baseline = _combine_training_data(
        target,
        fold.tuning_train,
        target_baseline,
        auxiliary,
        auxiliary_train,
        auxiliary_baseline,
    )
    validation_x = _with_furnace_indicator(
        target.x.loc[fold.tuning_validation], target.label
    )
    rows = []
    best_alpha = config.ridge_alphas[0]
    best_score = float("inf")
    for alpha in config.ridge_alphas:
        prediction = _fit_predict(
            train_x,
            train_y,
            train_baseline,
            validation_x,
            target_baseline.loc[fold.tuning_validation],
            alpha,
        )
        score = _selection_score(
            target.y.loc[fold.tuning_validation].to_numpy(dtype=float),
            prediction,
            config.targets,
        )
        rows.append(
            {
                "target_furnace": target.label,
                "fold": fold.fold,
                "training_scope": "pooled",
                "alpha": alpha,
                "tuning_score": score,
                "selected": False,
            }
        )
        if score < best_score:
            best_score = score
            best_alpha = alpha
    for row in rows:
        row["selected"] = row["alpha"] == best_alpha
    return float(best_alpha), rows


def _combine_training_data(
    target: PreparedFurnace,
    target_index: pd.Index,
    target_baseline: pd.DataFrame,
    auxiliary: PreparedFurnace,
    auxiliary_index: pd.Index,
    auxiliary_baseline: pd.DataFrame,
) -> tuple[pd.DataFrame, pd.DataFrame, pd.DataFrame]:
    x = pd.concat(
        [
            _with_furnace_indicator(target.x.loc[target_index], target.label),
            _with_furnace_indicator(
                auxiliary.x.loc[auxiliary_index], auxiliary.label
            ),
        ],
        ignore_index=True,
    )
    y = pd.concat(
        [target.y.loc[target_index], auxiliary.y.loc[auxiliary_index]],
        ignore_index=True,
    )
    baseline = pd.concat(
        [
            target_baseline.loc[target_index],
            auxiliary_baseline.loc[auxiliary_index],
        ],
        ignore_index=True,
    )
    return x, y, baseline


def _with_furnace_indicator(x: pd.DataFrame, label: str) -> pd.DataFrame:
    result = x.copy()
    result["furnace_2_indicator"] = 1.0 if label == "furnace_2" else 0.0
    return result


def _fit_predict(
    train_x: pd.DataFrame,
    train_y: pd.DataFrame,
    train_baseline: pd.DataFrame,
    evaluation_x: pd.DataFrame,
    evaluation_baseline: pd.DataFrame,
    alpha: float,
) -> np.ndarray:
    residual = train_y.reset_index(drop=True) - train_baseline.reset_index(drop=True)
    model = ResidualCorrectionModel(
        build_estimator(
            CandidateSpec("ridge", {"alpha": float(alpha)}),
            n_features=train_x.shape[1],
            n_samples=len(train_x),
        )
    ).fit(train_x.reset_index(drop=True), residual, train_y.reset_index(drop=True))
    return model.predict(
        evaluation_x.reset_index(drop=True),
        evaluation_baseline.reset_index(drop=True),
    )


def _transfer_evaluation(
    source: PreparedFurnace,
    target: PreparedFurnace,
    config: ProjectConfig,
    alpha: float,
) -> tuple[pd.DataFrame, pd.DataFrame]:
    folds = nested_expanding_walk_forward_splits(
        target.enriched,
        n_splits=config.walk_forward.n_splits,
        min_train_fraction=config.walk_forward.min_train_fraction,
        tuning_fraction=config.walk_forward.tuning_fraction,
    )
    prediction_frames: list[pd.DataFrame] = []
    for fold in folds:
        cutoff = pd.to_datetime(
            target.enriched.loc[fold.train, config.time_column]
        ).max()
        source_train = source.enriched.index[
            pd.to_datetime(source.enriched[config.time_column]).le(cutoff)
        ]
        if source_train.empty:
            raise ValueError(
                f"{source.label}: no rows are available before transfer cutoff {cutoff}"
            )
        fallback = source.y.loc[source_train].mean()
        source_baseline = last_available_slag_prediction(
            source.enriched, config.targets, fallback=fallback
        )
        target_baseline = last_available_slag_prediction(
            target.enriched, config.targets, fallback=fallback
        )
        prediction = _fit_predict(
            source.x.loc[source_train],
            source.y.loc[source_train],
            source_baseline.loc[source_train],
            target.x.loc[fold.evaluation],
            target_baseline.loc[fold.evaluation],
            alpha,
        )
        actual = target.y.loc[fold.evaluation].to_numpy(dtype=float)
        rows = pd.DataFrame(
            {
                "source_furnace": source.label,
                "target_furnace": target.label,
                "source_excel_row": target.enriched.loc[
                    fold.evaluation, "source_excel_row"
                ].to_numpy(),
                "DateBeg": target.enriched.loc[
                    fold.evaluation, config.time_column
                ].to_numpy(),
                "fold": fold.fold,
                "n_train": len(source_train),
                "training_cutoff": _date_text(cutoff),
            }
        )
        for position, target_name in enumerate(config.targets):
            rows[f"actual_{target_name}"] = actual[:, position]
            rows[f"baseline_{target_name}"] = target_baseline.loc[
                fold.evaluation, target_name
            ].to_numpy()
            rows[f"transfer_{target_name}"] = prediction[:, position]
            rows[f"abs_error_{target_name}"] = np.abs(
                prediction[:, position] - actual[:, position]
            )
        prediction_frames.append(rows)

    predictions = pd.concat(prediction_frames, ignore_index=True)
    actual = predictions[
        [f"actual_{target_name}" for target_name in config.targets]
    ].to_numpy(dtype=float)
    prediction = predictions[
        [f"transfer_{target_name}" for target_name in config.targets]
    ].to_numpy(dtype=float)
    metrics = _metric_rows(
        actual,
        prediction,
        config.targets,
        "causal_transfer_ridge",
        {
            "source_furnace": source.label,
            "target_furnace": target.label,
            "n_train": int(predictions["n_train"].max()),
            "n_evaluation": len(predictions),
            "n_folds": len(folds),
        },
        alpha,
    )
    return metrics, predictions


def _evaluate_saved_bundle(
    bundle: SlagPredictionBundle,
    target: PreparedFurnace,
    config: ProjectConfig,
) -> tuple[pd.DataFrame, pd.DataFrame]:
    scored = bundle.predict(target.cleaned)
    prediction = np.column_stack(
        [
            pd.to_numeric(
                scored[f"prediction_{name.removeprefix('lab_').rsplit('_', 1)[0]}"],
                errors="coerce",
            ).to_numpy()
            for name in config.targets
        ]
    )
    actual = target.y.to_numpy(dtype=float)
    metrics = _metric_rows(
        actual,
        prediction,
        config.targets,
        "current_saved_ridge_v2",
        {
            "source_furnace": "saved_model_training_data",
            "target_furnace": target.label,
            "n_train": bundle.metadata.get("training_rows"),
            "n_evaluation": len(target.y),
        },
        float(bundle.metadata.get("model_params", {}).get("alpha", np.nan)),
    )
    predictions = pd.DataFrame(
        {
            "target_furnace": target.label,
            "source_excel_row": target.enriched["source_excel_row"],
            "DateBeg": target.enriched[config.time_column],
            "prediction_status": scored["prediction_status"],
            "caution_reasons": scored["caution_reasons"],
        }
    )
    for position, target_name in enumerate(config.targets):
        oxide = target_name.removeprefix("lab_").rsplit("_", 1)[0]
        predictions[f"actual_{target_name}"] = actual[:, position]
        predictions[f"baseline_{target_name}"] = scored[f"baseline_{oxide}"]
        predictions[f"prediction_{target_name}"] = prediction[:, position]
        predictions[f"abs_error_{target_name}"] = np.abs(
            prediction[:, position] - actual[:, position]
        )
    return metrics, predictions


def _pooled_prediction_rows(
    target: PreparedFurnace,
    positions: pd.Index,
    fold: int,
    actual: np.ndarray,
    baseline: np.ndarray,
    local: np.ndarray,
    pooled: np.ndarray,
    targets: list[str],
) -> pd.DataFrame:
    result = pd.DataFrame(
        {
            "target_furnace": target.label,
            "source_excel_row": target.enriched.loc[
                positions, "source_excel_row"
            ].to_numpy(),
            "DateBeg": target.enriched.loc[positions, "DateBeg"].to_numpy(),
            "fold": fold,
        }
    )
    for column, target_name in enumerate(targets):
        result[f"actual_{target_name}"] = actual[:, column]
        result[f"baseline_{target_name}"] = baseline[:, column]
        result[f"local_ridge_{target_name}"] = local[:, column]
        result[f"pooled_ridge_{target_name}"] = pooled[:, column]
    return result


def _metric_rows(
    actual: np.ndarray,
    prediction: np.ndarray,
    targets: list[str],
    model: str,
    metadata: dict[str, Any],
    alpha: float,
) -> pd.DataFrame:
    metrics = regression_metrics(actual, prediction, targets)
    correlations = []
    for position in range(len(targets)):
        true = actual[:, position]
        pred = prediction[:, position]
        correlations.append(_safe_correlation(true, pred))
    metrics["correlation"] = correlations
    mean = {
        "target": "mean",
        "mae": float(metrics["mae"].mean()),
        "rmse": float(metrics["rmse"].mean()),
        "r2": float(metrics["r2"].mean()),
        "n": int(metrics["n"].min()),
        "correlation": float(metrics["correlation"].mean()),
    }
    result = pd.concat([metrics, pd.DataFrame([mean])], ignore_index=True)
    result.insert(0, "model", model)
    result["alpha"] = alpha
    for key, value in metadata.items():
        result[key] = value
    return result


def _overall_from_pooled_predictions(
    predictions: pd.DataFrame,
    targets: list[str],
) -> pd.DataFrame:
    frames = []
    for furnace, subset in predictions.groupby("target_furnace", sort=True):
        actual = subset[[f"actual_{target}" for target in targets]].to_numpy(
            dtype=float
        )
        for model, prefix in [
            ("last_available_slag", "baseline"),
            ("local_ridge", "local_ridge"),
            ("pooled_ridge_with_furnace_indicator", "pooled_ridge"),
        ]:
            prediction = subset[
                [f"{prefix}_{target}" for target in targets]
            ].to_numpy(dtype=float)
            frames.append(
                _metric_rows(
                    actual,
                    prediction,
                    targets,
                    model,
                    {"target_furnace": furnace, "fold": "all"},
                    np.nan,
                )
            )
    return pd.concat(frames, ignore_index=True)


def _pooled_bootstrap(
    predictions: pd.DataFrame,
    targets: list[str],
) -> pd.DataFrame:
    frames = []
    for furnace, subset in predictions.groupby("target_furnace", sort=True):
        bootstrap_input = subset[["DateBeg", "fold"]].copy()
        for target in targets:
            bootstrap_input[f"actual_{target}"] = subset[f"actual_{target}"]
            bootstrap_input[f"baseline_{target}"] = subset[
                f"local_ridge_{target}"
            ]
            bootstrap_input[f"prediction_{target}"] = subset[
                f"pooled_ridge_{target}"
            ]
        comparison = paired_block_bootstrap(
            bootstrap_input,
            targets,
            block_size=20,
            n_resamples=4000,
            random_state=42,
        )
        comparison.insert(0, "target_furnace", furnace)
        comparison.insert(1, "comparison", "pooled_vs_local")
        frames.append(comparison)
    return pd.concat(frames, ignore_index=True)


def _global_local_alpha(tuning: pd.DataFrame, furnace: str) -> float:
    subset = tuning[
        tuning["target_furnace"].eq(furnace)
        & tuning["training_scope"].eq("local")
    ]
    mean_scores = subset.groupby("alpha")["tuning_score"].mean()
    return float(mean_scores.idxmin())


def _selection_score(
    actual: np.ndarray,
    prediction: np.ndarray,
    targets: list[str],
) -> float:
    metrics = regression_metrics(actual, prediction, targets)
    return float(metrics["mae"].mean() + 0.25 * metrics["rmse"].mean())


def _error_quantiles(
    predictions: pd.DataFrame,
    prefix: str,
    targets: list[str],
) -> tuple[pd.Series, pd.Series]:
    q80 = {}
    q90 = {}
    for target in targets:
        error = (
            predictions[f"{prefix}_{target}"] - predictions[f"actual_{target}"]
        ).abs()
        q80[target] = float(error.quantile(0.80))
        q90[target] = float(error.quantile(0.90))
    return pd.Series(q80), pd.Series(q90)


def _dataset_profile(
    prepared: PreparedFurnace,
    config: ProjectConfig,
) -> dict[str, Any]:
    audit = prepared.audit
    dates = pd.to_datetime(prepared.enriched[config.time_column])
    return {
        "furnace": prepared.label,
        "source_rows": prepared.source_rows,
        "cleaned_rows": len(prepared.cleaned),
        "excluded_rows": int(audit["exclude_recommended"].sum()),
        "excluded_share": float(audit["exclude_recommended"].mean()),
        "hard_invalid_rows": int(audit["hard_invalid"].sum()),
        "current_history_duplicate_rows": int(
            audit["current_history_duplicate"].sum()
        ),
        "sum_outside_95_100_rows": int(audit["sum_physical_warning"].sum()),
        "period_start": _date_text(dates.min()),
        "period_end": _date_text(dates.max()),
        "feature_count": len(prepared.feature_columns),
    }


def _target_distribution(
    prepared: list[PreparedFurnace],
    targets: list[str],
) -> pd.DataFrame:
    rows = []
    for furnace in prepared:
        for target in targets:
            values = furnace.y[target]
            rows.append(
                {
                    "furnace": furnace.label,
                    "target": target,
                    "n": int(values.notna().sum()),
                    "mean": float(values.mean()),
                    "std": float(values.std()),
                    "median": float(values.median()),
                    "q05": float(values.quantile(0.05)),
                    "q95": float(values.quantile(0.95)),
                    "min": float(values.min()),
                    "max": float(values.max()),
                }
            )
    return pd.DataFrame(rows)


def _feature_drift(
    furnace_1: PreparedFurnace,
    furnace_2: PreparedFurnace,
) -> pd.DataFrame:
    rows = []
    for column in furnace_1.x.columns:
        first = pd.to_numeric(furnace_1.x[column], errors="coerce")
        second = pd.to_numeric(furnace_2.x[column], errors="coerce")
        pooled = pd.concat([first, second], ignore_index=True)
        scale = float(pooled.quantile(0.75) - pooled.quantile(0.25))
        if not np.isfinite(scale) or scale <= 1e-12:
            scale = 1.0
        rows.append(
            {
                "feature": column,
                "furnace_1_median": float(first.median()),
                "furnace_2_median": float(second.median()),
                "furnace_1_missing_share": float(first.isna().mean()),
                "furnace_2_missing_share": float(second.isna().mean()),
                "normalized_median_shift": float(
                    abs(first.median() - second.median()) / scale
                ),
            }
        )
    return pd.DataFrame(rows).sort_values(
        "normalized_median_shift", ascending=False
    )


def _summary(
    profile: pd.DataFrame,
    pooled_metrics: pd.DataFrame,
    transfer_metrics: pd.DataFrame,
    selected_alphas: dict[str, float],
    feature_count: int,
    current_model_metrics: pd.DataFrame,
    pooled_bootstrap: pd.DataFrame,
) -> dict[str, Any]:
    mean = pooled_metrics[pooled_metrics["target"].eq("mean")].set_index(
        ["target_furnace", "model"]
    )
    transfer_mean = transfer_metrics[
        transfer_metrics["target"].eq("mean")
    ].set_index(["source_furnace", "target_furnace"])
    result: dict[str, Any] = {
        "schema_equal": True,
        "common_feature_count": feature_count,
        "selected_alpha_furnace_1": selected_alphas["furnace_1"],
        "selected_alpha_furnace_2": selected_alphas["furnace_2"],
    }
    for row in profile.to_dict(orient="records"):
        label = row.pop("furnace")
        for key, value in row.items():
            result[f"{label}_{key}"] = value
    for furnace in ("furnace_1", "furnace_2"):
        local = float(mean.loc[(furnace, "local_ridge"), "mae"])
        pooled = float(
            mean.loc[(furnace, "pooled_ridge_with_furnace_indicator"), "mae"]
        )
        baseline = float(mean.loc[(furnace, "last_available_slag"), "mae"])
        result[f"{furnace}_baseline_mae"] = baseline
        result[f"{furnace}_local_ridge_mae"] = local
        result[f"{furnace}_pooled_ridge_mae"] = pooled
        result[f"{furnace}_pooled_delta_vs_local"] = pooled - local
        bootstrap_mean = pooled_bootstrap[
            pooled_bootstrap["target_furnace"].eq(furnace)
            & pooled_bootstrap["target"].eq("mean")
        ].iloc[0]
        result[f"{furnace}_pooled_improvement_ci95"] = [
            float(bootstrap_mean["ci95_low"]),
            float(bootstrap_mean["ci95_high"]),
        ]
        result[f"{furnace}_pooled_probability_of_improvement"] = float(
            bootstrap_mean["probability_of_improvement"]
        )
    result["transfer_furnace_1_to_furnace_2_mae"] = float(
        transfer_mean.loc[("furnace_1", "furnace_2"), "mae"]
    )
    result["transfer_furnace_2_to_furnace_1_mae"] = float(
        transfer_mean.loc[("furnace_2", "furnace_1"), "mae"]
    )
    if not current_model_metrics.empty:
        current_mean = current_model_metrics[
            current_model_metrics["target"].eq("mean")
        ].iloc[0]
        result["current_saved_model_on_furnace_2_mae"] = float(
            current_mean["mae"]
        )
    return result


def _summary_markdown(summary: dict[str, Any]) -> str:
    return "\n".join(
        [
            "# Межпечное сравнение модели прогнозирования состава шлака",
            "",
            f"- Очищенных строк первой печи: {summary['furnace_1_cleaned_rows']}.",
            f"- Очищенных строк второй печи: {summary['furnace_2_cleaned_rows']}.",
            f"- Локальная Ridge, первая печь: MAE {summary['furnace_1_local_ridge_mae']:.4f}.",
            f"- Локальная Ridge, вторая печь: MAE {summary['furnace_2_local_ridge_mae']:.4f}.",
            f"- Объединённая Ridge, первая печь: MAE {summary['furnace_1_pooled_ridge_mae']:.4f}.",
            f"- Объединённая Ridge, вторая печь: MAE {summary['furnace_2_pooled_ridge_mae']:.4f}.",
            f"- Перенос первой печи на вторую: MAE {summary['transfer_furnace_1_to_furnace_2_mae']:.4f}.",
            f"- Перенос второй печи на первую: MAE {summary['transfer_furnace_2_to_furnace_1_mae']:.4f}.",
            *(
                [
                    f"- Текущая сохранённая Ridge V2 на второй печи: MAE {summary['current_saved_model_on_furnace_2_mae']:.4f}."
                ]
                if "current_saved_model_on_furnace_2_mae" in summary
                else []
            ),
            "",
            "Объединённая модель и межпечной перенос используют только данные, доступные до начала соответствующего проверочного блока. Сохранённая модель второй печи является экспериментальной и не заменяет действующую production-модель.",
        ]
    )


def _source_metadata(path: str | Path) -> dict[str, Any]:
    source = Path(path)
    return {
        "path": str(source.resolve()),
        "name": source.name,
        "size_bytes": source.stat().st_size,
        "sha256": hashlib.sha256(source.read_bytes()).hexdigest(),
    }


def _safe_correlation(actual: np.ndarray, prediction: np.ndarray) -> float:
    if len(actual) < 2 or np.std(actual) <= 1e-12 or np.std(prediction) <= 1e-12:
        return float("nan")
    return float(np.corrcoef(actual, prediction)[0, 1])


def _date_text(value: Any) -> str:
    if pd.isna(value):
        return ""
    return pd.Timestamp(value).isoformat()
