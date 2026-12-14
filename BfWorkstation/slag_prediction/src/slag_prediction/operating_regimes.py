from __future__ import annotations

import hashlib
import json
from dataclasses import dataclass
from pathlib import Path
from typing import Any, Callable

import numpy as np
import pandas as pd

from .advanced_models import CandidateSpec, ResidualCorrectionModel, build_estimator
from .cleaning_quality import build_cleaning_audit, fit_cleaning_thresholds
from .config import ProjectConfig
from .data_loader import safe_numeric_frame
from .feature_groups import add_derived_features
from .history_features import add_extended_history_features, history_feature_groups
from .models import last_available_slag_prediction
from .physical_features import add_physical_features, candidate_feature_sets, prepare_feature_frame
from .validation import nested_expanding_walk_forward_splits


MODEL_COLUMNS = {
    "last_available_slag": "baseline",
    "ridge_v2_global": "global",
    "ridge_v2_regime_feature": "regime_feature",
    "ridge_v2_separate_regimes": "separate_regimes",
}
REGIME_ORDER = ["high_productivity", "normal", "quiet_operation"]


@dataclass
class OperatingRegimeResult:
    summary: dict[str, Any]
    cleaning_summary: pd.DataFrame
    row_audit: pd.DataFrame
    fold_thresholds: pd.DataFrame
    regime_counts: pd.DataFrame
    regime_periods: pd.DataFrame
    fold_metrics: pd.DataFrame
    overall_metrics: pd.DataFrame
    regime_metrics: pd.DataFrame
    time_segment_metrics: pd.DataFrame
    strategy_comparison: pd.DataFrame
    predictions: pd.DataFrame


def run_operating_regime_study(
    df: pd.DataFrame,
    config: ProjectConfig,
    min_regime_train_rows: int = 80,
) -> OperatingRegimeResult:
    thresholds = fit_cleaning_thresholds(df)
    audit = build_cleaning_audit(df, thresholds)
    keep_mask = ~audit["exclude_recommended"]
    cleaned = df.loc[keep_mask.to_numpy()].copy().reset_index(drop=True)
    cleaned_audit = audit.loc[keep_mask].reset_index(drop=True)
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
    feature_columns = list(
        dict.fromkeys(
            [
                *candidate_feature_sets(enriched)["slag_burden_full"],
                *history_feature_groups(enriched)["central"],
            ]
        )
    )
    forbidden = set(config.targets) | set(config.forbidden_columns)
    leaked = sorted(forbidden.intersection(feature_columns))
    if leaked:
        raise ValueError(f"Forbidden current-output features reached the model: {leaked}")

    x = prepare_feature_frame(enriched, feature_columns)
    y = safe_numeric_frame(enriched, config.targets)
    if y.isna().any().any():
        raise ValueError("Cleaned targets still contain missing values")
    operating = build_operating_features(enriched, config.time_column)
    folds = nested_expanding_walk_forward_splits(
        enriched,
        n_splits=config.walk_forward.n_splits,
        min_train_fraction=config.walk_forward.min_train_fraction,
        tuning_fraction=config.walk_forward.tuning_fraction,
    )
    if not folds:
        raise ValueError("Not enough rows for operating-regime walk-forward evaluation")

    metric_frames: list[pd.DataFrame] = []
    prediction_frames: list[pd.DataFrame] = []
    threshold_rows: list[dict[str, Any]] = []

    for fold in folds:
        tuning_baseline = last_available_slag_prediction(
            enriched,
            config.targets,
            fallback=y.loc[fold.tuning_train].mean(),
        )
        outer_baseline = last_available_slag_prediction(
            enriched,
            config.targets,
            fallback=y.loc[fold.train].mean(),
        )

        global_alpha = _select_alpha(
            x,
            y,
            tuning_baseline,
            fold.tuning_train,
            fold.tuning_validation,
            config.ridge_alphas,
            _predict_global,
        )
        tuning_regimes, _ = classify_operating_regimes(operating, fold.tuning_train)
        regime_feature_alpha = _select_alpha(
            x,
            y,
            tuning_baseline,
            fold.tuning_train,
            fold.tuning_validation,
            config.ridge_alphas,
            lambda feature_frame, target, baseline, train, evaluation, alpha: _predict_global(
                add_regime_indicators(feature_frame, tuning_regimes),
                target,
                baseline,
                train,
                evaluation,
                alpha,
            ),
        )
        separate_alpha = _select_alpha(
            x,
            y,
            tuning_baseline,
            fold.tuning_train,
            fold.tuning_validation,
            config.ridge_alphas,
            lambda feature_frame, target, baseline, train, evaluation, alpha: _predict_separate(
                feature_frame,
                target,
                baseline,
                train,
                evaluation,
                alpha,
                tuning_regimes,
                min_regime_train_rows,
            ),
        )

        regimes, regime_limits = classify_operating_regimes(operating, fold.train)
        threshold_rows.append(
            {
                "fold": fold.fold,
                "train_start": _date_text(enriched.loc[fold.train, config.time_column].min()),
                "train_end": _date_text(enriched.loc[fold.train, config.time_column].max()),
                "high_productivity_max_gap_minutes": regime_limits[0],
                "quiet_operation_min_gap_minutes": regime_limits[1],
                "global_alpha": global_alpha,
                "regime_feature_alpha": regime_feature_alpha,
                "separate_regimes_alpha": separate_alpha,
            }
        )

        global_prediction = _predict_global(
            x, y, outer_baseline, fold.train, fold.evaluation, global_alpha
        )
        regime_feature_prediction = _predict_global(
            add_regime_indicators(x, regimes),
            y,
            outer_baseline,
            fold.train,
            fold.evaluation,
            regime_feature_alpha,
        )
        separate_prediction = _predict_separate(
            x,
            y,
            outer_baseline,
            fold.train,
            fold.evaluation,
            separate_alpha,
            regimes,
            min_regime_train_rows,
        )

        metadata = {
            "fold": fold.fold,
            "n_train": len(fold.train),
            "n_evaluation": len(fold.evaluation),
            "train_start": _date_text(enriched.loc[fold.train, config.time_column].min()),
            "train_end": _date_text(enriched.loc[fold.train, config.time_column].max()),
            "evaluation_start": _date_text(enriched.loc[fold.evaluation, config.time_column].min()),
            "evaluation_end": _date_text(enriched.loc[fold.evaluation, config.time_column].max()),
        }
        actual = y.loc[fold.evaluation].to_numpy(dtype=float)
        baseline_values = outer_baseline.loc[fold.evaluation].to_numpy(dtype=float)
        for model, prediction in [
            ("last_available_slag", baseline_values),
            ("ridge_v2_global", global_prediction),
            ("ridge_v2_regime_feature", regime_feature_prediction),
            ("ridge_v2_separate_regimes", separate_prediction),
        ]:
            metric_frames.append(
                _metric_rows(actual, prediction, config.targets, model, metadata)
            )

        prediction_frames.append(
            _prediction_rows(
                enriched,
                operating,
                regimes,
                fold.evaluation,
                fold.fold,
                config.targets,
                actual,
                baseline_values,
                global_prediction,
                regime_feature_prediction,
                separate_prediction,
            )
        )

    fold_metrics = pd.concat(metric_frames, ignore_index=True)
    predictions = pd.concat(prediction_frames, ignore_index=True).sort_values(
        ["DateBeg", "fold"]
    )
    overall_metrics = _group_metrics(predictions, config.targets, [])
    regime_metrics = _group_metrics(predictions, config.targets, ["operating_regime"])
    time_segment_metrics = _group_metrics(predictions, config.targets, ["calendar_quarter"])
    regime_counts = (
        predictions.groupby("operating_regime", observed=True)
        .size()
        .rename("rows")
        .reset_index()
    )
    regime_counts["share"] = regime_counts["rows"] / len(predictions)
    regime_periods = _build_regime_periods(predictions)
    strategy_comparison = _strategy_comparison(fold_metrics, overall_metrics)
    cleaning_summary = _cleaning_summary(audit)
    row_audit = audit.copy()
    row_audit.insert(2, "included_recommended", ~audit["exclude_recommended"])
    best_strategy = strategy_comparison.sort_values("overall_mae").iloc[0]
    summary = {
        "source_rows": int(len(df)),
        "cleaned_rows": int(len(cleaned)),
        "excluded_rows": int((~keep_mask).sum()),
        "excluded_share": float((~keep_mask).mean()),
        "oof_rows": int(len(predictions)),
        "period_start": _date_text(cleaned[config.time_column].min()),
        "period_end": _date_text(cleaned[config.time_column].max()),
        "n_folds": len(folds),
        "n_features": int(x.shape[1]),
        "regime_basis": "past-only rolling median of the previous 12 release gaps",
        "best_strategy": str(best_strategy["model"]),
        "best_strategy_mae": float(best_strategy["overall_mae"]),
    }
    return OperatingRegimeResult(
        summary=summary,
        cleaning_summary=cleaning_summary,
        row_audit=row_audit,
        fold_thresholds=pd.DataFrame(threshold_rows),
        regime_counts=regime_counts,
        regime_periods=regime_periods,
        fold_metrics=fold_metrics,
        overall_metrics=overall_metrics,
        regime_metrics=regime_metrics,
        time_segment_metrics=time_segment_metrics,
        strategy_comparison=strategy_comparison,
        predictions=predictions,
    )


def build_operating_features(df: pd.DataFrame, time_column: str) -> pd.DataFrame:
    dates = pd.to_datetime(df[time_column], errors="coerce")
    gap = dates.diff().dt.total_seconds().div(60.0)
    gap = gap.where(gap.gt(0))
    result = pd.DataFrame(index=df.index)
    result["release_gap_minutes"] = gap
    result["rolling_gap_median_12"] = gap.rolling(12, min_periods=4).median()
    result["rolling_gap_mean_12"] = gap.rolling(12, min_periods=4).mean()
    result["rolling_release_rate_per_day"] = 1440.0 / result[
        "rolling_gap_median_12"
    ].where(result["rolling_gap_median_12"].gt(0))
    result["rolling_long_gap_share_12"] = (
        gap.gt(480).astype(float).rolling(12, min_periods=4).mean()
    )
    return result


def classify_operating_regimes(
    operating: pd.DataFrame,
    reference_index: pd.Index,
) -> tuple[pd.Series, tuple[float, float]]:
    reference = operating.loc[reference_index, "rolling_gap_median_12"].dropna()
    if len(reference) < 20:
        raise ValueError("Not enough historical release gaps to classify operating regimes")
    high_productivity_max = float(reference.quantile(1.0 / 3.0))
    quiet_operation_min = float(reference.quantile(2.0 / 3.0))
    values = operating["rolling_gap_median_12"].fillna(float(reference.median()))
    numeric = np.select(
        [values.le(high_productivity_max), values.ge(quiet_operation_min)],
        [0, 2],
        default=1,
    )
    stable_numeric = (
        pd.Series(numeric, index=operating.index)
        .rolling(5, min_periods=1)
        .median()
        .round()
        .astype(int)
    )
    labels = stable_numeric.map(dict(enumerate(REGIME_ORDER))).astype("string")
    return labels, (high_productivity_max, quiet_operation_min)


def add_regime_indicators(x: pd.DataFrame, regimes: pd.Series) -> pd.DataFrame:
    result = x.copy()
    for regime in REGIME_ORDER:
        result[f"operating_regime_{regime}"] = regimes.eq(regime).astype(float)
    return result


def write_operating_regime_outputs(
    result: OperatingRegimeResult,
    output_dir: str | Path,
    source_path: str | Path,
) -> dict[str, Path]:
    output = Path(output_dir)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)
    frames = {
        "cleaning_summary": result.cleaning_summary,
        "row_audit": result.row_audit,
        "fold_thresholds": result.fold_thresholds,
        "regime_counts": result.regime_counts,
        "regime_periods": result.regime_periods,
        "fold_metrics": result.fold_metrics,
        "overall_metrics": result.overall_metrics,
        "regime_metrics": result.regime_metrics,
        "time_segment_metrics": result.time_segment_metrics,
        "strategy_comparison": result.strategy_comparison,
        "predictions": result.predictions,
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
    payload_path = output / "operating_regime_payload.json"
    payload_path.write_text(
        json.dumps(payload, ensure_ascii=False, indent=2), encoding="utf-8"
    )
    paths["payload"] = payload_path
    summary_path = output / "SUMMARY.md"
    summary_path.write_text(_render_summary(result), encoding="utf-8")
    paths["summary"] = summary_path
    return paths


def _select_alpha(
    x: pd.DataFrame,
    y: pd.DataFrame,
    baseline: pd.DataFrame,
    train_index: pd.Index,
    evaluation_index: pd.Index,
    alphas: list[float],
    predictor: Callable[..., np.ndarray],
) -> float:
    actual = y.loc[evaluation_index].to_numpy(dtype=float)
    best: tuple[float, float] | None = None
    for alpha in alphas:
        prediction = predictor(
            x, y, baseline, train_index, evaluation_index, float(alpha)
        )
        score = float(np.mean(np.abs(actual - prediction)))
        candidate = (score, float(alpha))
        if best is None or candidate < best:
            best = candidate
    assert best is not None
    return best[1]


def _predict_global(
    x: pd.DataFrame,
    y: pd.DataFrame,
    baseline: pd.DataFrame,
    train_index: pd.Index,
    evaluation_index: pd.Index,
    alpha: float,
) -> np.ndarray:
    model = ResidualCorrectionModel(
        build_estimator(CandidateSpec("ridge", {"alpha": alpha}), x.shape[1], len(train_index))
    ).fit(
        x.loc[train_index],
        y.loc[train_index] - baseline.loc[train_index],
        y.loc[train_index],
    )
    return model.predict(x.loc[evaluation_index], baseline.loc[evaluation_index])


def _predict_separate(
    x: pd.DataFrame,
    y: pd.DataFrame,
    baseline: pd.DataFrame,
    train_index: pd.Index,
    evaluation_index: pd.Index,
    alpha: float,
    regimes: pd.Series,
    min_regime_train_rows: int,
) -> np.ndarray:
    prediction = _predict_global(
        x, y, baseline, train_index, evaluation_index, alpha
    )
    evaluation_positions = {value: position for position, value in enumerate(evaluation_index)}
    for regime in REGIME_ORDER:
        regime_train = train_index[regimes.loc[train_index].eq(regime).to_numpy()]
        regime_evaluation = evaluation_index[
            regimes.loc[evaluation_index].eq(regime).to_numpy()
        ]
        if len(regime_train) < min_regime_train_rows or len(regime_evaluation) == 0:
            continue
        regime_prediction = _predict_global(
            x, y, baseline, regime_train, regime_evaluation, alpha
        )
        for offset, row_index in enumerate(regime_evaluation):
            prediction[evaluation_positions[row_index]] = regime_prediction[offset]
    return prediction


def _metric_rows(
    actual: np.ndarray,
    prediction: np.ndarray,
    targets: list[str],
    model: str,
    metadata: dict[str, Any],
) -> pd.DataFrame:
    rows = []
    for target_index, target in enumerate(targets):
        rows.append(
            {
                **metadata,
                "model": model,
                "target": target,
                **_metrics(actual[:, target_index], prediction[:, target_index]),
            }
        )
    component_metrics = pd.DataFrame(rows)
    rows.append(
        {
            **metadata,
            "model": model,
            "target": "mean",
            **{
                metric: float(component_metrics[metric].mean())
                for metric in ["mae", "rmse", "bias", "correlation", "r2"]
            },
        }
    )
    return pd.DataFrame(rows)


def _prediction_rows(
    enriched: pd.DataFrame,
    operating: pd.DataFrame,
    regimes: pd.Series,
    evaluation_index: pd.Index,
    fold: int,
    targets: list[str],
    actual: np.ndarray,
    baseline: np.ndarray,
    global_prediction: np.ndarray,
    regime_feature_prediction: np.ndarray,
    separate_prediction: np.ndarray,
) -> pd.DataFrame:
    result = pd.DataFrame(
        {
            "row_index": evaluation_index.to_numpy(dtype=int),
            "source_excel_row": enriched.loc[evaluation_index, "source_excel_row"].to_numpy(),
            "DateBeg": pd.to_datetime(enriched.loc[evaluation_index, "DateBeg"]).to_numpy(),
            "fold": fold,
            "operating_regime": regimes.loc[evaluation_index].to_numpy(),
            "release_gap_minutes": operating.loc[evaluation_index, "release_gap_minutes"].to_numpy(),
            "rolling_gap_median_12": operating.loc[evaluation_index, "rolling_gap_median_12"].to_numpy(),
            "rolling_release_rate_per_day": operating.loc[evaluation_index, "rolling_release_rate_per_day"].to_numpy(),
        }
    )
    result["calendar_quarter"] = result["DateBeg"].dt.to_period("Q").astype(str)
    arrays = {
        "actual": actual,
        "baseline": baseline,
        "global": global_prediction,
        "regime_feature": regime_feature_prediction,
        "separate_regimes": separate_prediction,
    }
    for prefix, values in arrays.items():
        for target_index, target in enumerate(targets):
            result[f"{prefix}_{target}"] = values[:, target_index]
    return result


def _group_metrics(
    predictions: pd.DataFrame,
    targets: list[str],
    group_columns: list[str],
) -> pd.DataFrame:
    grouped = [((), predictions)] if not group_columns else predictions.groupby(group_columns, observed=True)
    rows: list[dict[str, Any]] = []
    for key, group in grouped:
        keys = key if isinstance(key, tuple) else (key,)
        metadata = dict(zip(group_columns, keys))
        for model, prefix in MODEL_COLUMNS.items():
            model_rows = []
            for target in targets:
                model_rows.append(
                    {
                        **metadata,
                        "model": model,
                        "target": target,
                        "n": len(group),
                        **_metrics(
                            group[f"actual_{target}"].to_numpy(dtype=float),
                            group[f"{prefix}_{target}"].to_numpy(dtype=float),
                        ),
                    }
                )
            rows.extend(model_rows)
            component_metrics = pd.DataFrame(model_rows)
            rows.append(
                {
                    **metadata,
                    "model": model,
                    "target": "mean",
                    "n": len(group),
                    **{
                        metric: float(component_metrics[metric].mean())
                        for metric in ["mae", "rmse", "bias", "correlation", "r2"]
                    },
                }
            )
    return pd.DataFrame(rows)


def _metrics(actual: np.ndarray, prediction: np.ndarray) -> dict[str, float]:
    actual_values = np.asarray(actual, dtype=float)
    predicted_values = np.asarray(prediction, dtype=float)
    error = predicted_values - actual_values
    correlation = (
        float(np.corrcoef(actual_values, predicted_values)[0, 1])
        if len(actual_values) > 1
        and np.nanstd(actual_values) > 1e-12
        and np.nanstd(predicted_values) > 1e-12
        else np.nan
    )
    denominator = float(np.sum((actual_values - np.mean(actual_values)) ** 2))
    r2 = 1.0 - float(np.sum(error**2)) / denominator if denominator > 1e-12 else np.nan
    return {
        "mae": float(np.mean(np.abs(error))),
        "rmse": float(np.sqrt(np.mean(error**2))),
        "bias": float(np.mean(error)),
        "correlation": correlation,
        "r2": r2,
    }


def _strategy_comparison(
    fold_metrics: pd.DataFrame,
    overall_metrics: pd.DataFrame,
) -> pd.DataFrame:
    mean_folds = fold_metrics[fold_metrics["target"].eq("mean")]
    global_folds = mean_folds[mean_folds["model"].eq("ridge_v2_global")].set_index("fold")
    overall_mean = overall_metrics[overall_metrics["target"].eq("mean")].set_index("model")
    rows = []
    for model in MODEL_COLUMNS:
        current = mean_folds[mean_folds["model"].eq(model)].set_index("fold")
        rows.append(
            {
                "model": model,
                "overall_mae": float(overall_mean.loc[model, "mae"]),
                "overall_rmse": float(overall_mean.loc[model, "rmse"]),
                "mae_delta_vs_global_ridge": float(
                    overall_mean.loc[model, "mae"]
                    - overall_mean.loc["ridge_v2_global", "mae"]
                ),
                "folds_won_vs_global_ridge": int(
                    (current["mae"] < global_folds["mae"] - 1e-12).sum()
                ),
                "folds": int(len(global_folds)),
            }
        )
    return pd.DataFrame(rows)


def _build_regime_periods(predictions: pd.DataFrame) -> pd.DataFrame:
    ordered = predictions.sort_values(["fold", "DateBeg"]).copy()
    ordered["period_number"] = (
        ordered.groupby("fold")["operating_regime"]
        .transform(lambda values: values.ne(values.shift()).cumsum())
    )
    return (
        ordered.groupby(["fold", "period_number", "operating_regime"], observed=True)
        .agg(
            period_start=("DateBeg", "min"),
            period_end=("DateBeg", "max"),
            rows=("DateBeg", "size"),
            median_gap_minutes=("rolling_gap_median_12", "median"),
            median_releases_per_day=("rolling_release_rate_per_day", "median"),
        )
        .reset_index()
    )


def _cleaning_summary(audit: pd.DataFrame) -> pd.DataFrame:
    definitions = [
        ("source_rows", pd.Series(True, index=audit.index)),
        ("hard_invalid", audit["hard_invalid"]),
        ("consensus_10", audit["consensus_10"]),
        ("excluded_recommended", audit["exclude_recommended"]),
        ("kept_recommended", ~audit["exclude_recommended"]),
    ]
    return pd.DataFrame(
        [
            {"item": name, "rows": int(mask.sum()), "share": float(mask.mean())}
            for name, mask in definitions
        ]
    )


def _render_summary(result: OperatingRegimeResult) -> str:
    comparison = result.strategy_comparison.sort_values("overall_mae")
    lines = [
        "# Исследование режимов работы доменной печи",
        "",
        f"После очистки сохранено {result.summary['cleaned_rows']} из {result.summary['source_rows']} строк.",
        f"Вневыборочная оценка содержит {result.summary['oof_rows']} строк пяти будущих блоков.",
        "Режим определяется только по прошлой сглаженной частоте выпусков; границы пересчитываются внутри train каждого фолда.",
        "",
        "| Стратегия | MAE | RMSE | Разница MAE к глобальной Ridge |",
        "| --- | ---: | ---: | ---: |",
    ]
    for row in comparison.itertuples(index=False):
        lines.append(
            f"| {row.model} | {row.overall_mae:.4f} | {row.overall_rmse:.4f} | {row.mae_delta_vs_global_ridge:+.4f} |"
        )
    lines.extend(
        [
            "",
            "Раздельная стратегия считается улучшением только при отрицательной разнице MAE и победе в большинстве временных блоков.",
            "",
        ]
    )
    return "\n".join(lines)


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
