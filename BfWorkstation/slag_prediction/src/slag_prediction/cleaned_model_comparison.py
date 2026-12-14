from __future__ import annotations

import hashlib
import json
from dataclasses import dataclass
from pathlib import Path
from typing import Any

import numpy as np
import pandas as pd

from .advanced_models import CandidateSpec, ResidualCorrectionModel, build_estimator
from .cleaning_quality import (
    build_cleaning_audit,
    fit_cleaning_thresholds,
)
from .config import ProjectConfig
from .data_loader import safe_numeric_frame
from .feature_groups import add_derived_features
from .history_features import add_extended_history_features, history_feature_groups
from .metrics import regression_metrics
from .models import last_available_slag_prediction
from .physical_features import add_physical_features, candidate_feature_sets, prepare_feature_frame
from .recurrent_models import (
    GRUConfig,
    default_gru_candidates,
    default_lstm_candidates,
    fit_residual_gru,
    tune_residual_gru,
)
from .statistical_validation import paired_block_bootstrap
from .validation import nested_expanding_walk_forward_splits


@dataclass
class CleanedComparisonResult:
    summary: dict[str, Any]
    cleaning_summary: pd.DataFrame
    cleaned_rows: pd.DataFrame
    excluded_rows: pd.DataFrame
    fold_metrics: pd.DataFrame
    overall_metrics: pd.DataFrame
    fold_summary: pd.DataFrame
    ridge_tuning: pd.DataFrame
    gru_tuning: pd.DataFrame
    lstm_tuning: pd.DataFrame
    predictions: pd.DataFrame
    bootstrap: pd.DataFrame


def run_cleaned_model_comparison(
    df: pd.DataFrame,
    config: ProjectConfig,
    gru_candidates: list[GRUConfig] | None = None,
    lstm_candidates: list[GRUConfig] | None = None,
    expected_cleaned_rows: int | None = None,
) -> CleanedComparisonResult:
    thresholds = fit_cleaning_thresholds(df)
    audit = build_cleaning_audit(df, thresholds)
    keep_mask = ~audit["exclude_recommended"]
    cleaned = df.loc[keep_mask.to_numpy()].copy().reset_index(drop=True)
    cleaned_audit = audit.loc[keep_mask].reset_index(drop=True)
    excluded_audit = audit.loc[~keep_mask].reset_index(drop=True)
    if expected_cleaned_rows is not None and len(cleaned) != expected_cleaned_rows:
        raise ValueError(
            f"Expected {expected_cleaned_rows} cleaned rows, got {len(cleaned)}"
        )

    cleaned["source_excel_row"] = cleaned_audit["source_excel_row"].to_numpy()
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
    y = safe_numeric_frame(enriched, config.targets)
    if y.isna().any().any():
        raise ValueError("Cleaned targets still contain missing values")

    folds = nested_expanding_walk_forward_splits(
        enriched,
        n_splits=config.walk_forward.n_splits,
        min_train_fraction=config.walk_forward.min_train_fraction,
        tuning_fraction=config.walk_forward.tuning_fraction,
    )
    gru_candidate_set = gru_candidates or default_gru_candidates()
    lstm_candidate_set = lstm_candidates or default_lstm_candidates()
    feature_values = x.to_numpy(dtype=float)
    target_values = y.to_numpy(dtype=float)
    metric_frames: list[pd.DataFrame] = []
    prediction_frames: list[pd.DataFrame] = []
    ridge_tuning_rows: list[dict[str, Any]] = []
    gru_tuning_rows: list[dict[str, Any]] = []
    lstm_tuning_rows: list[dict[str, Any]] = []

    for fold in folds:
        train_positions = fold.train.to_numpy(dtype=int)
        tuning_train_positions = fold.tuning_train.to_numpy(dtype=int)
        tuning_validation_positions = fold.tuning_validation.to_numpy(dtype=int)
        evaluation_positions = fold.evaluation.to_numpy(dtype=int)

        tuning_baseline = last_available_slag_prediction(
            enriched,
            config.targets,
            fallback=y.loc[fold.tuning_train].mean(),
        )
        selected_alpha, ridge_rows = _tune_ridge(
            x,
            y,
            tuning_baseline,
            fold.tuning_train,
            fold.tuning_validation,
            config,
            fold.fold,
        )
        ridge_tuning_rows.extend(ridge_rows)

        outer_baseline = last_available_slag_prediction(
            enriched,
            config.targets,
            fallback=y.loc[fold.train].mean(),
        )
        ridge_prediction = _fit_ridge_predict(
            x,
            y,
            outer_baseline,
            fold.train,
            fold.evaluation,
            selected_alpha,
        )

        tuning_baseline_values = tuning_baseline.to_numpy(dtype=float)
        tuning_residual_values = target_values - tuning_baseline_values
        best_gru: tuple[float, object] | None = None
        fold_gru_rows: list[dict[str, Any]] = []
        for candidate in gru_candidate_set:
            tuning = tune_residual_gru(
                feature_values=feature_values,
                residual_values=tuning_residual_values,
                target_values=target_values,
                baseline_values=tuning_baseline_values,
                train_positions=tuning_train_positions,
                validation_positions=tuning_validation_positions,
                config=candidate,
            )
            score = _selection_score(
                target_values[tuning.validation_positions],
                tuning.validation_prediction,
                config.targets,
            )
            row = {
                "fold": fold.fold,
                **candidate.to_dict(),
                "best_epoch": tuning.best_epoch,
                "validation_loss": tuning.validation_loss,
                "tuning_score": score,
                "parameter_count": tuning.parameter_count,
                "selected": False,
            }
            fold_gru_rows.append(row)
            if best_gru is None or score < best_gru[0]:
                best_gru = (score, tuning)

        assert best_gru is not None
        _, selected_tuning = best_gru
        for row in fold_gru_rows:
            row["selected"] = row["label"] == selected_tuning.config.label
        gru_tuning_rows.extend(fold_gru_rows)

        best_lstm: tuple[float, object] | None = None
        fold_lstm_rows: list[dict[str, Any]] = []
        for candidate in lstm_candidate_set:
            tuning = tune_residual_gru(
                feature_values=feature_values,
                residual_values=tuning_residual_values,
                target_values=target_values,
                baseline_values=tuning_baseline_values,
                train_positions=tuning_train_positions,
                validation_positions=tuning_validation_positions,
                config=candidate,
            )
            score = _selection_score(
                target_values[tuning.validation_positions],
                tuning.validation_prediction,
                config.targets,
            )
            row = {
                "fold": fold.fold,
                **candidate.to_dict(),
                "best_epoch": tuning.best_epoch,
                "validation_loss": tuning.validation_loss,
                "tuning_score": score,
                "parameter_count": tuning.parameter_count,
                "selected": False,
            }
            fold_lstm_rows.append(row)
            if best_lstm is None or score < best_lstm[0]:
                best_lstm = (score, tuning)

        assert best_lstm is not None
        _, selected_lstm_tuning = best_lstm
        for row in fold_lstm_rows:
            row["selected"] = row["label"] == selected_lstm_tuning.config.label
        lstm_tuning_rows.extend(fold_lstm_rows)

        outer_baseline_values = outer_baseline.to_numpy(dtype=float)
        outer_residual_values = target_values - outer_baseline_values
        gru_model = fit_residual_gru(
            feature_values=feature_values,
            residual_values=outer_residual_values,
            target_values=target_values,
            train_positions=train_positions,
            config=selected_tuning.config,
            epochs=selected_tuning.best_epoch,
        )
        gru_prediction = gru_model.predict(
            feature_values,
            evaluation_positions,
            outer_baseline_values[evaluation_positions],
        )
        lstm_model = fit_residual_gru(
            feature_values=feature_values,
            residual_values=outer_residual_values,
            target_values=target_values,
            train_positions=train_positions,
            config=selected_lstm_tuning.config,
            epochs=selected_lstm_tuning.best_epoch,
        )
        lstm_prediction = lstm_model.predict(
            feature_values,
            evaluation_positions,
            outer_baseline_values[evaluation_positions],
        )
        actual = target_values[evaluation_positions]
        baseline_prediction = outer_baseline_values[evaluation_positions]
        metadata = {
            "fold": fold.fold,
            "n_train": len(fold.train),
            "n_evaluation": len(fold.evaluation),
            "train_start": _date_text(enriched.loc[fold.train, config.time_column].min()),
            "train_end": _date_text(enriched.loc[fold.train, config.time_column].max()),
            "evaluation_start": _date_text(
                enriched.loc[fold.evaluation, config.time_column].min()
            ),
            "evaluation_end": _date_text(
                enriched.loc[fold.evaluation, config.time_column].max()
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
                    {"alpha": np.nan, "model_config": "baseline"},
                ),
                _metric_rows(
                    actual,
                    ridge_prediction,
                    config.targets,
                    "ridge_v2_cleaned",
                    metadata,
                    {"alpha": selected_alpha, "model_config": "v1_plus_central"},
                ),
                _metric_rows(
                    actual,
                    gru_prediction,
                    config.targets,
                    "residual_gru",
                    metadata,
                    {
                        "alpha": np.nan,
                        "model_config": selected_tuning.config.label,
                        "lookback": selected_tuning.config.lookback,
                        "hidden_size": selected_tuning.config.hidden_size,
                        "epochs": gru_model.fitted_epochs,
                        "parameter_count": gru_model.parameter_count,
                    },
                ),
                _metric_rows(
                    actual,
                    lstm_prediction,
                    config.targets,
                    "residual_lstm",
                    metadata,
                    {
                        "alpha": np.nan,
                        "model_config": selected_lstm_tuning.config.label,
                        "lookback": selected_lstm_tuning.config.lookback,
                        "hidden_size": selected_lstm_tuning.config.hidden_size,
                        "epochs": lstm_model.fitted_epochs,
                        "parameter_count": lstm_model.parameter_count,
                    },
                ),
            ]
        )
        prediction_frames.append(
            _prediction_rows(
                enriched,
                evaluation_positions,
                fold.fold,
                config.targets,
                actual,
                baseline_prediction,
                ridge_prediction,
                gru_prediction,
                lstm_prediction,
            )
        )

    fold_metrics = pd.concat(metric_frames, ignore_index=True)
    predictions = pd.concat(prediction_frames, ignore_index=True).sort_values(
        ["DateBeg", "fold"]
    )
    overall_metrics = _overall_metrics(predictions, config.targets)
    fold_summary = fold_metrics[fold_metrics["target"] == "mean"].copy()
    bootstrap_frames = []
    for comparison_name, prediction_prefix in [
        ("gru_vs_ridge", "gru"),
        ("lstm_vs_ridge", "lstm"),
    ]:
        bootstrap_input = predictions[["DateBeg", "fold"]].copy()
        for target in config.targets:
            bootstrap_input[f"actual_{target}"] = predictions[f"actual_{target}"]
            bootstrap_input[f"baseline_{target}"] = predictions[f"ridge_{target}"]
            bootstrap_input[f"prediction_{target}"] = predictions[
                f"{prediction_prefix}_{target}"
            ]
        comparison_bootstrap = paired_block_bootstrap(
            bootstrap_input,
            config.targets,
            block_size=20,
            n_resamples=4000,
            random_state=42,
        )
        comparison_bootstrap.insert(0, "comparison", comparison_name)
        bootstrap_frames.append(comparison_bootstrap)
    bootstrap = pd.concat(bootstrap_frames, ignore_index=True)

    comparison = _comparison_summary(overall_metrics, fold_summary, bootstrap)
    cleaning_summary = _cleaning_summary(audit)
    cleaned_rows = cleaned_audit[
        [
            "source_excel_row",
            config.time_column,
            "recommended_action",
            "quality_reasons",
            "test_count_10",
            "review_score",
        ]
    ].copy()
    excluded_rows = excluded_audit[
        [
            "source_excel_row",
            config.time_column,
            "recommended_action",
            "quality_reasons",
            "test_count_10",
            "review_score",
        ]
    ].copy()
    summary = {
        "source_rows": int(len(df)),
        "cleaned_rows": int(len(cleaned)),
        "excluded_rows": int((~keep_mask).sum()),
        "excluded_share": float((~keep_mask).mean()),
        "cleaning_threshold_scope": "full_sample_retrospective",
        "feature_set": "v1_plus_central",
        "n_features": int(x.shape[1]),
        "n_folds": len(folds),
        "oof_rows": int(len(predictions)),
        "period_start": _date_text(cleaned[config.time_column].min()),
        "period_end": _date_text(cleaned[config.time_column].max()),
        **comparison,
    }
    return CleanedComparisonResult(
        summary=summary,
        cleaning_summary=cleaning_summary,
        cleaned_rows=cleaned_rows,
        excluded_rows=excluded_rows,
        fold_metrics=fold_metrics,
        overall_metrics=overall_metrics,
        fold_summary=fold_summary,
        ridge_tuning=pd.DataFrame(ridge_tuning_rows),
        gru_tuning=pd.DataFrame(gru_tuning_rows),
        lstm_tuning=pd.DataFrame(lstm_tuning_rows),
        predictions=predictions,
        bootstrap=bootstrap,
    )


def write_cleaned_comparison_outputs(
    result: CleanedComparisonResult,
    output_dir: str | Path,
    source_path: str | Path,
) -> dict[str, Path]:
    output = Path(output_dir)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)
    frames = {
        "cleaning_summary": result.cleaning_summary,
        "cleaned_rows": result.cleaned_rows,
        "excluded_rows": result.excluded_rows,
        "fold_metrics": result.fold_metrics,
        "overall_metrics": result.overall_metrics,
        "fold_summary": result.fold_summary,
        "ridge_tuning": result.ridge_tuning,
        "gru_tuning": result.gru_tuning,
        "lstm_tuning": result.lstm_tuning,
        "predictions": result.predictions,
        "bootstrap": result.bootstrap,
    }
    paths: dict[str, Path] = {}
    for name, frame in frames.items():
        path = tables / f"{name}.csv"
        frame.to_csv(path, index=False, encoding="utf-8-sig")
        paths[name] = path

    source = Path(source_path)
    payload = {
        "source": str(source.resolve()),
        "source_sha256": hashlib.sha256(source.read_bytes()).hexdigest(),
        "summary": result.summary,
        **{name: _records(frame) for name, frame in frames.items()},
    }
    payload_path = output / "comparison_payload.json"
    payload_path.write_text(
        json.dumps(payload, ensure_ascii=False, indent=2), encoding="utf-8"
    )
    report_path = output / "SUMMARY.md"
    report_path.write_text(_render_summary(result), encoding="utf-8")
    paths["payload"] = payload_path
    paths["report"] = report_path
    return paths


def _tune_ridge(
    x: pd.DataFrame,
    y: pd.DataFrame,
    baseline: pd.DataFrame,
    train_index: pd.Index,
    validation_index: pd.Index,
    config: ProjectConfig,
    fold: int,
) -> tuple[float, list[dict[str, Any]]]:
    rows = []
    best_alpha = config.ridge_alphas[0]
    best_score = np.inf
    for alpha in config.ridge_alphas:
        prediction = _fit_ridge_predict(
            x, y, baseline, train_index, validation_index, alpha
        )
        score = _selection_score(
            y.loc[validation_index].to_numpy(dtype=float),
            prediction,
            config.targets,
        )
        rows.append(
            {
                "fold": fold,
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
    return best_alpha, rows


def _fit_ridge_predict(
    x: pd.DataFrame,
    y: pd.DataFrame,
    baseline: pd.DataFrame,
    train_index: pd.Index,
    evaluation_index: pd.Index,
    alpha: float,
) -> np.ndarray:
    residual = y.loc[train_index] - baseline.loc[train_index]
    model = ResidualCorrectionModel(
        build_estimator(
            CandidateSpec("ridge", {"alpha": alpha}),
            n_features=x.shape[1],
            n_samples=len(train_index),
        )
    ).fit(x.loc[train_index], residual, y.loc[train_index])
    return model.predict(x.loc[evaluation_index], baseline.loc[evaluation_index])


def _selection_score(
    actual: np.ndarray,
    prediction: np.ndarray,
    targets: list[str],
) -> float:
    metrics = regression_metrics(actual, prediction, targets)
    return float(metrics["mae"].mean() + 0.25 * metrics["rmse"].mean())


def _metric_rows(
    actual: np.ndarray,
    prediction: np.ndarray,
    targets: list[str],
    model: str,
    metadata: dict[str, Any],
    extras: dict[str, Any],
) -> pd.DataFrame:
    metrics = regression_metrics(actual, prediction, targets)
    correlations = []
    for position in range(len(targets)):
        true = actual[:, position]
        pred = prediction[:, position]
        correlations.append(float(np.corrcoef(true, pred)[0, 1]))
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
    for key, value in {**metadata, **extras}.items():
        result[key] = value
    return result


def _prediction_rows(
    df: pd.DataFrame,
    positions: np.ndarray,
    fold: int,
    targets: list[str],
    actual: np.ndarray,
    baseline: np.ndarray,
    ridge: np.ndarray,
    gru: np.ndarray,
    lstm: np.ndarray,
) -> pd.DataFrame:
    result = pd.DataFrame(
        {
            "row_position": positions,
            "source_excel_row": df.loc[positions, "source_excel_row"].to_numpy(),
            "DateBeg": df.loc[positions, "DateBeg"].to_numpy(),
            "fold": fold,
        }
    )
    for column, target in enumerate(targets):
        result[f"actual_{target}"] = actual[:, column]
        result[f"baseline_{target}"] = baseline[:, column]
        result[f"ridge_{target}"] = ridge[:, column]
        result[f"gru_{target}"] = gru[:, column]
        result[f"lstm_{target}"] = lstm[:, column]
        result[f"ridge_abs_error_{target}"] = np.abs(ridge[:, column] - actual[:, column])
        result[f"gru_abs_error_{target}"] = np.abs(gru[:, column] - actual[:, column])
        result[f"lstm_abs_error_{target}"] = np.abs(lstm[:, column] - actual[:, column])
    return result


def _overall_metrics(predictions: pd.DataFrame, targets: list[str]) -> pd.DataFrame:
    rows = []
    for model, prefix in [
        ("last_available_slag", "baseline"),
        ("ridge_v2_cleaned", "ridge"),
        ("residual_gru", "gru"),
        ("residual_lstm", "lstm"),
    ]:
        actual = predictions[[f"actual_{target}" for target in targets]].to_numpy(
            dtype=float
        )
        prediction = predictions[[f"{prefix}_{target}" for target in targets]].to_numpy(
            dtype=float
        )
        metrics = _metric_rows(
            actual,
            prediction,
            targets,
            model,
            {"fold": "all"},
            {},
        )
        rows.append(metrics)
    return pd.concat(rows, ignore_index=True)


def _comparison_summary(
    overall: pd.DataFrame,
    folds: pd.DataFrame,
    bootstrap: pd.DataFrame,
) -> dict[str, Any]:
    mean = overall[overall["target"] == "mean"].set_index("model")
    ridge_mae = float(mean.loc["ridge_v2_cleaned", "mae"])
    gru_mae = float(mean.loc["residual_gru", "mae"])
    ridge_rmse = float(mean.loc["ridge_v2_cleaned", "rmse"])
    gru_rmse = float(mean.loc["residual_gru", "rmse"])
    lstm_mae = float(mean.loc["residual_lstm", "mae"])
    lstm_rmse = float(mean.loc["residual_lstm", "rmse"])
    pivot = folds.pivot(index="fold", columns="model", values="mae")
    gru_wins = int(
        (pivot["residual_gru"] < pivot["ridge_v2_cleaned"] - 1e-12).sum()
    )
    lstm_wins = int(
        (pivot["residual_lstm"] < pivot["ridge_v2_cleaned"] - 1e-12).sum()
    )
    gru_bootstrap_mean = bootstrap[
        (bootstrap["comparison"] == "gru_vs_ridge")
        & (bootstrap["target"] == "mean")
    ].iloc[0]
    lstm_bootstrap_mean = bootstrap[
        (bootstrap["comparison"] == "lstm_vs_ridge")
        & (bootstrap["target"] == "mean")
    ].iloc[0]
    return {
        "ridge_v2_mae": ridge_mae,
        "ridge_v2_rmse": ridge_rmse,
        "gru_mae": gru_mae,
        "gru_rmse": gru_rmse,
        "gru_mae_delta_vs_ridge": gru_mae - ridge_mae,
        "gru_rmse_delta_vs_ridge": gru_rmse - ridge_rmse,
        "gru_folds_won": gru_wins,
        "gru_bootstrap_improvement_ci95": [
            float(gru_bootstrap_mean["ci95_low"]),
            float(gru_bootstrap_mean["ci95_high"]),
        ],
        "gru_probability_of_improvement": float(
            gru_bootstrap_mean["probability_of_improvement"]
        ),
        "lstm_mae": lstm_mae,
        "lstm_rmse": lstm_rmse,
        "lstm_mae_delta_vs_ridge": lstm_mae - ridge_mae,
        "lstm_rmse_delta_vs_ridge": lstm_rmse - ridge_rmse,
        "lstm_folds_won": lstm_wins,
        "lstm_bootstrap_improvement_ci95": [
            float(lstm_bootstrap_mean["ci95_low"]),
            float(lstm_bootstrap_mean["ci95_high"]),
        ],
        "lstm_probability_of_improvement": float(
            lstm_bootstrap_mean["probability_of_improvement"]
        ),
        "historical_uncleaned_ridge_v2_mae": 0.5104058954229951,
    }


def _cleaning_summary(audit: pd.DataFrame) -> pd.DataFrame:
    definitions = [
        ("source_rows", pd.Series(True, index=audit.index)),
        ("hard_invalid", audit["hard_invalid"]),
        ("basicity_top_10", audit["basicity_top_10"]),
        ("sum_tail_10", audit["sum_tail_10"]),
        ("local_top_10", audit["local_top_10"]),
        ("consensus_10", audit["consensus_10"]),
        ("exclude_recommended", audit["exclude_recommended"]),
        ("kept_for_modeling", ~audit["exclude_recommended"]),
    ]
    return pd.DataFrame(
        [
            {
                "item": name,
                "rows": int(mask.sum()),
                "share": float(mask.mean()),
            }
            for name, mask in definitions
        ]
    )


def _render_summary(result: CleanedComparisonResult) -> str:
    summary = result.summary
    recurrent_winner = "GRU" if summary["gru_mae"] <= summary["lstm_mae"] else "LSTM"
    best_recurrent_mae = min(summary["gru_mae"], summary["lstm_mae"])
    decision = (
        f"{recurrent_winner} стала лучшей рекуррентной моделью, но "
        f"{'превзошла' if best_recurrent_mae < summary['ridge_v2_mae'] else 'не превзошла'} "
        "Ridge v2 на очищенной выборке."
    )
    return "\n".join(
        [
            "# Сравнение Ridge v2, GRU и LSTM на очищенной выборке",
            "",
            decision,
            "",
            f"- Строк после очистки: {summary['cleaned_rows']}.",
            f"- OOF-строк в пяти будущих блоках: {summary['oof_rows']}.",
            f"- Ridge v2 MAE: {summary['ridge_v2_mae']:.4f}.",
            f"- GRU MAE: {summary['gru_mae']:.4f}.",
            f"- LSTM MAE: {summary['lstm_mae']:.4f}.",
            f"- Разность GRU - Ridge: {summary['gru_mae_delta_vs_ridge']:.4f}.",
            f"- Разность LSTM - Ridge: {summary['lstm_mae_delta_vs_ridge']:.4f}.",
            f"- GRU выиграла фолдов: {summary['gru_folds_won']} из {summary['n_folds']}.",
            f"- LSTM выиграла фолдов: {summary['lstm_folds_won']} из {summary['n_folds']}.",
            "",
            f"Важно: маска {summary['cleaned_rows']} строк была зафиксирована по всему "
            "исследуемому интервалу. Это ретроспективный эксперимент; для финального "
            "production-gate пороги очистки должны подбираться отдельно внутри каждого "
            "обучающего фолда.",
            "",
        ]
    )


def _records(frame: pd.DataFrame) -> list[dict[str, Any]]:
    clean = frame.replace({np.nan: None, np.inf: None, -np.inf: None}).copy()
    for column in clean.columns:
        if pd.api.types.is_datetime64_any_dtype(clean[column]):
            clean[column] = clean[column].dt.strftime("%Y-%m-%dT%H:%M:%S")
    return clean.to_dict(orient="records")


def _date_text(value: object) -> str:
    if pd.isna(value):
        return ""
    return pd.Timestamp(value).isoformat()
