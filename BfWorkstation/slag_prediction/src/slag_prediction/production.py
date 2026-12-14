from __future__ import annotations

from dataclasses import dataclass
from datetime import datetime, timezone

import joblib
import numpy as np
import pandas as pd
import sklearn

from .advanced_models import CandidateSpec, ResidualCorrectionModel, build_estimator
from .feature_groups import add_derived_features
from .history_features import add_extended_history_features, history_feature_groups
from .models import last_available_slag_prediction
from .physical_features import add_physical_features, candidate_feature_sets, prepare_feature_frame
from .schema import OXIDES


@dataclass
class SlagPredictionBundle:
    version: str
    targets: list[str]
    feature_set: str
    feature_columns: list[str]
    correction_model: ResidualCorrectionModel
    fallback: pd.Series
    feature_low: pd.Series
    feature_high: pd.Series
    error_q80: pd.Series
    error_q90: pd.Series
    delay_threshold_minutes: int
    shutdown_threshold_minutes: int
    metadata: dict[str, object]
    normalized_error_q80: pd.Series | None = None
    normalized_error_q90: pd.Series | None = None
    burden_change_scale: pd.Series | None = None
    burden_change_threshold: float | None = None
    last_training_burden: pd.Series | None = None

    def predict(self, df: pd.DataFrame) -> pd.DataFrame:
        enriched = add_extended_history_features(
            add_physical_features(
                add_derived_features(df, self.delay_threshold_minutes, self.shutdown_threshold_minutes)
            )
        )
        missing_columns = [column for column in self.feature_columns if column not in enriched.columns]
        x = prepare_feature_frame(enriched, self.feature_columns).reindex(columns=self.feature_columns)
        baseline = last_available_slag_prediction(enriched, self.targets, fallback=self.fallback)
        prediction = self.correction_model.predict(x, baseline)

        available = x.notna()
        outside = x.lt(self.feature_low, axis=1) | x.gt(self.feature_high, axis=1)
        outside_share = (outside & available).sum(axis=1) / available.sum(axis=1).clip(lower=1)
        missing_share = x.isna().mean(axis=1)
        interval = pd.to_numeric(enriched.get("interval_1"), errors="coerce")
        after_long_stop = interval.gt(self.shutdown_threshold_minutes)
        interval_columns = [column for column in ["interval_1", "interval_2", "interval_3"] if column in enriched]
        negative_interval = enriched[interval_columns].apply(pd.to_numeric, errors="coerce").lt(0).any(axis=1)
        burden_change = self._burden_change_score(enriched)
        large_burden_change = burden_change.gt(
            float(getattr(self, "burden_change_threshold", np.inf) or np.inf)
        )
        caution = (
            (missing_share > 0.20)
            | (outside_share > 0.25)
            | after_long_stop
            | large_burden_change
            | negative_interval
            | (len(missing_columns) > 0)
        )
        status = np.where(caution, "caution", "normal")
        uncertainty_factor = (
            1.0
            + 0.75 * after_long_stop.astype(float)
            + 0.50 * large_burden_change.astype(float)
            + 2.00 * missing_share
            + 1.50 * outside_share
            + 1.00 * negative_interval.astype(float)
        )

        result = pd.DataFrame(index=df.index)
        if "DateBeg" in enriched.columns:
            result["DateBeg"] = enriched["DateBeg"]
        result["model_version"] = self.version
        result["prediction_status"] = status
        result["missing_feature_share"] = missing_share
        result["out_of_range_feature_share"] = outside_share
        result["burden_change_score"] = burden_change
        result["uncertainty_factor"] = uncertainty_factor
        result["missing_model_columns"] = ",".join(missing_columns)
        result["caution_reasons"] = [
            _prediction_caution_reasons(
                bool(after_long_stop.iloc[i]),
                bool(large_burden_change.iloc[i]),
                float(missing_share.iloc[i]),
                float(outside_share.iloc[i]),
                bool(negative_interval.iloc[i]),
                missing_columns,
            )
            for i in range(len(enriched))
        ]

        for position, target in enumerate(self.targets):
            oxide = target.removeprefix("lab_").rsplit("_", 1)[0]
            target_prediction = prediction[:, position]
            target_baseline = baseline[target].to_numpy(dtype=float)
            result[f"baseline_{oxide}"] = target_baseline
            result[f"prediction_{oxide}"] = target_prediction
            result[f"correction_{oxide}"] = target_prediction - target_baseline
            normalized80 = getattr(self, "normalized_error_q80", None)
            normalized90 = getattr(self, "normalized_error_q90", None)
            width80 = (
                float(normalized80[target]) * uncertainty_factor
                if normalized80 is not None
                else float(self.error_q80[target]) * uncertainty_factor
            )
            width90 = (
                float(normalized90[target]) * uncertainty_factor
                if normalized90 is not None
                else float(self.error_q90[target]) * uncertainty_factor
            )
            result[f"lower80_{oxide}"] = np.clip(
                target_prediction - width80,
                self.correction_model.target_low_[position],
                self.correction_model.target_high_[position],
            )
            result[f"upper80_{oxide}"] = np.clip(
                target_prediction + width80,
                self.correction_model.target_low_[position],
                self.correction_model.target_high_[position],
            )
            result[f"lower90_{oxide}"] = np.clip(
                target_prediction - width90,
                self.correction_model.target_low_[position],
                self.correction_model.target_high_[position],
            )
            result[f"upper90_{oxide}"] = np.clip(
                target_prediction + width90,
                self.correction_model.target_low_[position],
                self.correction_model.target_high_[position],
            )
            result[f"error90_{oxide}"] = width90
        return result

    def _burden_change_score(self, enriched: pd.DataFrame) -> pd.Series:
        columns = [f"{oxide}_{lag}" for oxide in OXIDES for lag in range(1, 8) if f"{oxide}_{lag}" in enriched]
        burden = enriched[columns].apply(pd.to_numeric, errors="coerce")
        scale = getattr(self, "burden_change_scale", None)
        if scale is None or len(columns) == 0:
            return pd.Series(np.nan, index=enriched.index)
        change = burden.diff().abs()
        last_training = getattr(self, "last_training_burden", None)
        if last_training is not None and len(burden):
            change.iloc[0] = (burden.iloc[0] - last_training.reindex(columns)).abs()
        return change.div(scale.reindex(columns).replace(0, 1.0), axis=1).median(axis=1)

    def save(self, path: str) -> None:
        joblib.dump(self, path, compress=3)

    @staticmethod
    def load(path: str) -> "SlagPredictionBundle":
        return joblib.load(path)


def fit_production_bundle(
    df: pd.DataFrame,
    targets: list[str],
    feature_set: str,
    spec: CandidateSpec,
    error_q80: pd.Series,
    error_q90: pd.Series,
    delay_threshold_minutes: int = 120,
    shutdown_threshold_minutes: int = 480,
    metadata: dict[str, object] | None = None,
    normalized_error_q80: pd.Series | None = None,
    normalized_error_q90: pd.Series | None = None,
    version: str = "slag-residual-ridge-v1",
) -> SlagPredictionBundle:
    enriched = add_extended_history_features(
        add_physical_features(
            add_derived_features(df, delay_threshold_minutes, shutdown_threshold_minutes)
        )
    )
    feature_sets = candidate_feature_sets(enriched, include_process=False)
    history_groups = history_feature_groups(enriched)
    feature_sets["v1_plus_central"] = feature_sets["slag_burden_full"] + history_groups["central"]
    feature_sets["v1_plus_variability"] = feature_sets["slag_burden_full"] + history_groups["variability"]
    if feature_set not in feature_sets:
        raise ValueError(f"Unknown feature set: {feature_set}")
    feature_columns = feature_sets[feature_set]
    x = prepare_feature_frame(enriched, feature_columns)
    y = enriched[targets].apply(pd.to_numeric, errors="coerce")
    fallback = y.mean()
    baseline = last_available_slag_prediction(enriched, targets, fallback=fallback)
    residual = y - baseline
    correction_model = ResidualCorrectionModel(
        build_estimator(spec, x.shape[1], len(x))
    ).fit(x, residual, y)

    bundle_metadata = dict(metadata or {})
    bundle_metadata.update(
        {
            "created_at_utc": datetime.now(timezone.utc).isoformat(),
            "training_rows": len(df),
            "training_start": str(enriched["DateBeg"].min()) if "DateBeg" in enriched else "",
            "training_end": str(enriched["DateBeg"].max()) if "DateBeg" in enriched else "",
            "model_family": spec.family,
            "model_params": spec.params,
            "feature_set": feature_set,
            "n_features": len(feature_columns),
            "sklearn_version": sklearn.__version__,
        }
    )
    burden_columns = [f"{oxide}_{lag}" for oxide in OXIDES for lag in range(1, 8) if f"{oxide}_{lag}" in enriched]
    burden = enriched[burden_columns].apply(pd.to_numeric, errors="coerce")
    burden_scale = (burden.quantile(0.75) - burden.quantile(0.25)).where(lambda values: values > 1e-12, 1.0)
    burden_change = burden.diff().abs().div(burden_scale, axis=1).median(axis=1)
    return SlagPredictionBundle(
        version=version,
        targets=targets,
        feature_set=feature_set,
        feature_columns=feature_columns,
        correction_model=correction_model,
        fallback=fallback,
        feature_low=x.quantile(0.005),
        feature_high=x.quantile(0.995),
        error_q80=error_q80.reindex(targets),
        error_q90=error_q90.reindex(targets),
        delay_threshold_minutes=delay_threshold_minutes,
        shutdown_threshold_minutes=shutdown_threshold_minutes,
        metadata=bundle_metadata,
        normalized_error_q80=normalized_error_q80.reindex(targets) if normalized_error_q80 is not None else None,
        normalized_error_q90=normalized_error_q90.reindex(targets) if normalized_error_q90 is not None else None,
        burden_change_scale=burden_scale,
        burden_change_threshold=float(burden_change.quantile(0.95)),
        last_training_burden=burden.iloc[-1],
    )


def _prediction_caution_reasons(
    after_long_stop: bool,
    large_burden_change: bool,
    missing_share: float,
    outside_share: float,
    negative_interval: bool,
    missing_columns: list[str],
) -> str:
    reasons = []
    if after_long_stop:
        reasons.append("after_long_stop")
    if large_burden_change:
        reasons.append("large_burden_change")
    if missing_share > 0.20:
        reasons.append("many_missing_features")
    if outside_share > 0.25:
        reasons.append("out_of_range_features")
    if negative_interval:
        reasons.append("negative_interval_data_error")
    if missing_columns:
        reasons.append("missing_model_columns")
    return ",".join(reasons)
