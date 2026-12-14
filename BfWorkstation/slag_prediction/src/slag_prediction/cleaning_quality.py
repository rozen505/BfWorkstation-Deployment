from __future__ import annotations

from dataclasses import asdict, dataclass
from typing import Any

import numpy as np
import pandas as pd

from .schema import OXIDES, TARGETS, TIME_COLUMN


@dataclass(frozen=True)
class CleaningThresholds:
    reference_sum: float
    sum_mad: float
    basicity_delta_median: float
    basicity_delta_mad: float
    basicity_score_cutoff_5: float
    basicity_score_cutoff_10: float
    sum_low_5: float
    sum_high_5: float
    sum_low_10: float
    sum_high_10: float
    local_component_mad: dict[str, float]
    local_score_cutoff_5: float
    local_score_cutoff_10: float
    fitted_rows: int

    def to_dict(self) -> dict[str, Any]:
        return asdict(self)


def fit_cleaning_thresholds(df: pd.DataFrame) -> CleaningThresholds:
    prepared = _prepare(df)
    slag_sum = prepared[TARGETS].sum(axis=1).round(6)
    reference_sum = float(slag_sum.median())
    sum_mad = _positive_mad(slag_sum)
    delta = _slag_basicity(prepared) - _aggregate_burden_basicity(prepared)
    delta_median = float(delta.median())
    delta_mad = _positive_mad(delta)
    basicity_score = _robust_score(delta, delta_median, delta_mad)

    normalized = _normalize_targets(prepared, slag_sum, reference_sum)
    local_absolute = _local_absolute_deviation(normalized)
    local_component_mad = {
        oxide: _positive_mad(local_absolute[oxide]) for oxide in OXIDES
    }
    local_score = _local_vector_score(local_absolute, local_component_mad)

    return CleaningThresholds(
        reference_sum=reference_sum,
        sum_mad=sum_mad,
        basicity_delta_median=delta_median,
        basicity_delta_mad=delta_mad,
        basicity_score_cutoff_5=float(basicity_score.quantile(0.95)),
        basicity_score_cutoff_10=float(basicity_score.quantile(0.90)),
        sum_low_5=float(slag_sum.quantile(0.025)),
        sum_high_5=float(slag_sum.quantile(0.975)),
        sum_low_10=float(slag_sum.quantile(0.05)),
        sum_high_10=float(slag_sum.quantile(0.95)),
        local_component_mad=local_component_mad,
        local_score_cutoff_5=float(local_score.quantile(0.95)),
        local_score_cutoff_10=float(local_score.quantile(0.90)),
        fitted_rows=int(len(prepared)),
    )


def build_cleaning_audit(
    df: pd.DataFrame,
    thresholds: CleaningThresholds | None = None,
) -> pd.DataFrame:
    prepared = _prepare(df)
    fitted = thresholds or fit_cleaning_thresholds(prepared)
    audit = pd.DataFrame(index=prepared.index)
    if "source_excel_row" in prepared.columns:
        audit["source_excel_row"] = pd.to_numeric(
            prepared["source_excel_row"], errors="coerce"
        ).to_numpy()
    else:
        audit["source_excel_row"] = np.arange(2, len(prepared) + 2)
    audit[TIME_COLUMN] = prepared[TIME_COLUMN]

    for target in TARGETS:
        audit[target] = prepared[target]

    for lag in range(1, 8):
        audit[f"burden_basicity_{lag}"] = _safe_ratio(
            prepared[f"CaO_{lag}"], prepared[f"SiO2_{lag}"]
        )
    audit["burden_basicity_agg"] = _aggregate_burden_basicity(prepared)
    audit["slag_basicity"] = _slag_basicity(prepared)
    audit["basicity_delta"] = (
        audit["slag_basicity"] - audit["burden_basicity_agg"]
    )
    audit["basicity_deviation_from_expected"] = (
        audit["basicity_delta"] - fitted.basicity_delta_median
    ).abs()
    audit["basicity_robust_score"] = _robust_score(
        audit["basicity_delta"],
        fitted.basicity_delta_median,
        fitted.basicity_delta_mad,
    )
    audit["basicity_physics_warning"] = audit["basicity_delta"].le(0)
    audit["basicity_top_5"] = audit["basicity_robust_score"].ge(
        fitted.basicity_score_cutoff_5
    )
    audit["basicity_top_10"] = audit["basicity_robust_score"].ge(
        fitted.basicity_score_cutoff_10
    )

    slag_sum = prepared[TARGETS].sum(axis=1).round(6)
    audit["slag_sum_major"] = slag_sum
    audit["slag_sum_deviation"] = slag_sum - fitted.reference_sum
    audit["slag_sum_robust_score"] = _robust_score(
        slag_sum, fitted.reference_sum, fitted.sum_mad
    )
    audit["sum_tail_5"] = slag_sum.lt(fitted.sum_low_5) | slag_sum.gt(
        fitted.sum_high_5
    )
    audit["sum_tail_10"] = slag_sum.lt(fitted.sum_low_10) | slag_sum.gt(
        fitted.sum_high_10
    )
    audit["sum_physical_warning"] = slag_sum.lt(95.0) | slag_sum.gt(100.0)

    normalized = _normalize_targets(prepared, slag_sum, fitted.reference_sum)
    for oxide in OXIDES:
        audit[f"normalized_{oxide}"] = normalized[oxide]
        audit[f"normalized_share_{oxide}"] = prepared[f"lab_{oxide}_1"] / slag_sum
    audit["normalized_sum_major"] = normalized.sum(axis=1)

    local_absolute = _local_absolute_deviation(normalized)
    local_components = pd.DataFrame(index=prepared.index)
    for oxide in OXIDES:
        local_components[oxide] = _robust_score(
            local_absolute[oxide], 0.0, fitted.local_component_mad[oxide]
        )
        audit[f"local_score_{oxide}"] = local_components[oxide]
    audit["local_vector_score"] = np.sqrt(
        local_components.pow(2).mean(axis=1)
    )
    audit["local_top_5"] = audit["local_vector_score"].ge(
        fitted.local_score_cutoff_5
    )
    audit["local_top_10"] = audit["local_vector_score"].ge(
        fitted.local_score_cutoff_10
    )

    target_invalid = prepared[TARGETS].isna().any(axis=1) | prepared[TARGETS].le(
        0
    ).any(axis=1)
    history_duplicate_columns = []
    for flag_index, lag in [(1, 2), (2, 3), (3, 4)]:
        history_columns = [f"lab_{oxide}_{lag}" for oxide in OXIDES]
        if not all(column in prepared.columns for column in history_columns):
            continue
        available = pd.Series(True, index=prepared.index)
        exist_column = f"exist_{flag_index}"
        if exist_column in prepared.columns:
            available = pd.to_numeric(
                prepared[exist_column], errors="coerce"
            ).fillna(0).eq(1)
        exact_components = []
        for oxide in OXIDES:
            current = pd.to_numeric(prepared[f"lab_{oxide}_1"], errors="coerce")
            previous = pd.to_numeric(prepared[f"lab_{oxide}_{lag}"], errors="coerce")
            exact_components.append(current.sub(previous).abs().le(1e-9))
        column = f"current_history_duplicate_lag_{lag}"
        audit[column] = available & pd.concat(exact_components, axis=1).all(axis=1)
        history_duplicate_columns.append(column)
    audit["current_history_duplicate"] = (
        audit[history_duplicate_columns].any(axis=1)
        if history_duplicate_columns
        else False
    )
    audit["hard_invalid"] = (
        target_invalid
        | prepared[TIME_COLUMN].isna()
        | audit["sum_physical_warning"]
        | audit["current_history_duplicate"]
    )
    audit["test_count_5"] = audit[
        ["basicity_top_5", "sum_tail_5", "local_top_5"]
    ].sum(axis=1)
    audit["test_count_10"] = audit[
        ["basicity_top_10", "sum_tail_10", "local_top_10"]
    ].sum(axis=1)
    audit["consensus_5"] = audit["test_count_5"].ge(2)
    audit["consensus_10"] = audit["test_count_10"].ge(2)

    audit["exclude_basicity_5"] = audit["hard_invalid"] | audit["basicity_top_5"]
    audit["exclude_basicity_10"] = audit["hard_invalid"] | audit["basicity_top_10"]
    audit["exclude_consensus_5"] = audit["hard_invalid"] | audit["consensus_5"]
    audit["exclude_consensus_10"] = audit["hard_invalid"] | audit["consensus_10"]
    audit["exclude_recommended"] = audit["exclude_consensus_10"]
    audit["recommended_action"] = audit.apply(_recommended_action, axis=1)
    audit["quality_reasons"] = audit.apply(_quality_reasons, axis=1)
    audit["review_score"] = (
        10.0 * audit["test_count_10"]
        + audit[
            ["basicity_robust_score", "slag_sum_robust_score", "local_vector_score"]
        ].max(axis=1)
    )
    return audit


def build_basicity_variant_summary(df: pd.DataFrame) -> pd.DataFrame:
    prepared = _prepare(df)
    slag_basicity = _slag_basicity(prepared)
    variants: list[tuple[str, pd.Series]] = [
        (
            f"turn_{lag}",
            _safe_ratio(prepared[f"CaO_{lag}"], prepared[f"SiO2_{lag}"]),
        )
        for lag in range(1, 8)
    ]
    variants.extend(
        [
            ("aggregate_1_6", _aggregate_burden_basicity(prepared, range(1, 7))),
            ("aggregate_1_7", _aggregate_burden_basicity(prepared, range(1, 8))),
        ]
    )
    rows = []
    for name, burden_basicity in variants:
        delta = slag_basicity - burden_basicity
        rows.append(
            {
                "variant": name,
                "valid_rows": int(delta.notna().sum()),
                "slag_higher_count": int(delta.gt(0).sum()),
                "slag_higher_share": float(delta.gt(0).mean()),
                "delta_mean": float(delta.mean()),
                "delta_median": float(delta.median()),
                "delta_q05": float(delta.quantile(0.05)),
                "delta_q95": float(delta.quantile(0.95)),
                "pearson_correlation": float(slag_basicity.corr(burden_basicity)),
                "spearman_correlation": float(
                    slag_basicity.corr(burden_basicity, method="spearman")
                ),
            }
        )
    return pd.DataFrame(rows)


def build_correlation_summary(audit: pd.DataFrame) -> pd.DataFrame:
    rows = []
    slag_sum = audit["slag_sum_major"]
    for oxide in OXIDES:
        raw = audit[f"lab_{oxide}_1"]
        rows.append(
            {
                "component": oxide,
                "corr_sum_raw": float(slag_sum.corr(raw)),
                "corr_sum_without_component": float(slag_sum.sub(raw).corr(raw)),
                "corr_sum_normalized_share": float(
                    slag_sum.corr(audit[f"normalized_share_{oxide}"])
                ),
            }
        )
    return pd.DataFrame(rows)


def build_scenario_summary(audit: pd.DataFrame) -> pd.DataFrame:
    definitions = [
        ("raw_no_filter", None, "Reference: no row exclusion and raw targets."),
        (
            "normalize_only",
            None,
            "No row exclusion; targets are closed to the fitted reference sum.",
        ),
        (
            "basicity_top_5",
            "exclude_basicity_5",
            "Teacher sensitivity case: remove the 5% largest basicity deviations plus hard-invalid rows.",
        ),
        (
            "basicity_top_10",
            "exclude_basicity_10",
            "Teacher sensitivity case: remove the 10% largest basicity deviations plus hard-invalid rows.",
        ),
        (
            "consensus_top_5",
            "exclude_consensus_5",
            "Remove hard-invalid rows and rows confirmed by at least two strict 5% tests.",
        ),
        (
            "recommended_consensus_10",
            "exclude_recommended",
            "Recommended: remove hard-invalid rows and rows confirmed by at least two 10% tests.",
        ),
    ]
    rows = []
    for name, column, purpose in definitions:
        excluded = pd.Series(False, index=audit.index) if column is None else audit[column]
        rows.append(
            {
                "scenario": name,
                "rows_total": int(len(audit)),
                "rows_excluded": int(excluded.sum()),
                "rows_kept": int((~excluded).sum()),
                "excluded_share": float(excluded.mean()),
                "purpose": purpose,
            }
        )
    return pd.DataFrame(rows)


def _prepare(df: pd.DataFrame) -> pd.DataFrame:
    required = [
        TIME_COLUMN,
        *TARGETS,
        *[f"{oxide}_{lag}" for oxide in ("CaO", "SiO2") for lag in range(1, 8)],
    ]
    missing = [column for column in required if column not in df.columns]
    if missing:
        raise ValueError(f"Cleaning audit requires columns: {missing}")
    prepared = df.copy()
    prepared[TIME_COLUMN] = pd.to_datetime(prepared[TIME_COLUMN], errors="coerce")
    prepared = prepared.sort_values(TIME_COLUMN).reset_index(drop=True)
    numeric_columns = [*TARGETS, *[column for column in required if column != TIME_COLUMN]]
    for column in dict.fromkeys(numeric_columns):
        prepared[column] = pd.to_numeric(prepared[column], errors="coerce")
    return prepared


def _aggregate_burden_basicity(
    df: pd.DataFrame, lags: range = range(1, 8)
) -> pd.Series:
    cao = df[[f"CaO_{lag}" for lag in lags]].sum(axis=1, min_count=1)
    sio2 = df[[f"SiO2_{lag}" for lag in lags]].sum(axis=1, min_count=1)
    return _safe_ratio(cao, sio2)


def _slag_basicity(df: pd.DataFrame) -> pd.Series:
    return _safe_ratio(df["lab_CaO_1"], df["lab_SiO2_1"])


def _normalize_targets(
    df: pd.DataFrame, slag_sum: pd.Series, reference_sum: float
) -> pd.DataFrame:
    normalized = pd.DataFrame(index=df.index)
    for oxide in OXIDES:
        normalized[oxide] = df[f"lab_{oxide}_1"] * reference_sum / slag_sum
    return normalized


def _local_absolute_deviation(normalized: pd.DataFrame) -> pd.DataFrame:
    local_median = normalized.rolling(7, center=True, min_periods=4).median()
    return normalized.sub(local_median).abs()


def _local_vector_score(
    local_absolute: pd.DataFrame, component_mad: dict[str, float]
) -> pd.Series:
    component_scores = pd.DataFrame(index=local_absolute.index)
    for oxide in OXIDES:
        component_scores[oxide] = _robust_score(
            local_absolute[oxide], 0.0, component_mad[oxide]
        )
    return np.sqrt(component_scores.pow(2).mean(axis=1))


def _positive_mad(values: pd.Series) -> float:
    median = float(values.median())
    mad = float(values.sub(median).abs().median())
    return mad if np.isfinite(mad) and mad > 1e-12 else 1e-12


def _robust_score(values: pd.Series, center: float, mad: float) -> pd.Series:
    return values.sub(center).abs() / (1.4826 * max(mad, 1e-12))


def _safe_ratio(numerator: pd.Series, denominator: pd.Series) -> pd.Series:
    bottom = pd.to_numeric(denominator, errors="coerce")
    return pd.to_numeric(numerator, errors="coerce") / bottom.where(
        bottom.abs() > 1e-12
    )


def _recommended_action(row: pd.Series) -> str:
    if bool(row["hard_invalid"]):
        return "exclude_hard"
    if bool(row["consensus_10"]):
        return "exclude_candidate"
    if bool(row["basicity_physics_warning"]) or int(row["test_count_10"]) >= 1:
        return "manual_review"
    return "keep"


def _quality_reasons(row: pd.Series) -> str:
    reasons = []
    for column, label in [
        ("sum_physical_warning", "sum_outside_95_100"),
        ("basicity_physics_warning", "slag_basicity_not_higher"),
        ("basicity_top_10", "basicity_top_10"),
        ("sum_tail_10", "sum_tail_10"),
        ("local_top_10", "local_composition_jump_top_10"),
        ("consensus_10", "two_of_three_tests"),
        ("current_history_duplicate", "current_analysis_matches_available_history"),
    ]:
        if bool(row[column]):
            reasons.append(label)
    return ",".join(reasons)
