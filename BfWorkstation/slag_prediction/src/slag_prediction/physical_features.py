from __future__ import annotations

import re

import numpy as np
import pandas as pd

from .feature_groups import (
    apply_lag_availability,
    burden_oxide_columns,
    lab_history_columns,
    leakage_guard,
    process_columns,
)
from .schema import OXIDES, PROCESS_PREFIXES


def add_physical_features(df: pd.DataFrame) -> pd.DataFrame:
    enriched = df.copy()
    _add_burden_features(enriched)
    _add_slag_history_features(enriched)
    _add_process_summary_features(enriched)
    return enriched


def candidate_feature_sets(df: pd.DataFrame, include_process: bool = False) -> dict[str, list[str]]:
    slag = lab_history_columns(df) + _columns_with_prefix(df, "slag_")
    burden_raw = burden_oxide_columns(df)
    burden_engineered = _columns_with_prefix(df, "burden_")
    process_summary = _columns_with_prefix(df, "process_summary_") if include_process else []

    feature_sets = {
        "slag_burden_compact": slag + burden_engineered,
        "slag_burden_full": slag + burden_raw + burden_engineered,
    }
    if process_summary:
        feature_sets["slag_burden_process_summary"] = slag + burden_engineered + process_summary
        feature_sets["slag_process_summary"] = slag + process_summary

    return {name: leakage_guard(_unique(columns)) for name, columns in feature_sets.items()}


def prepare_feature_frame(df: pd.DataFrame, columns: list[str]) -> pd.DataFrame:
    numeric = pd.DataFrame(
        {column: pd.to_numeric(df[column], errors="coerce") for column in columns if column in df.columns},
        index=df.index,
    )
    return apply_lag_availability(df, numeric)


def _add_burden_features(df: pd.DataFrame) -> None:
    for oxide in OXIDES:
        columns = [f"{oxide}_{lag}" for lag in range(1, 8) if f"{oxide}_{lag}" in df.columns]
        if not columns:
            continue
        values = df[columns].apply(pd.to_numeric, errors="coerce")
        prefix = f"burden_{oxide}"
        df[f"{prefix}_mean"] = values.mean(axis=1)
        df[f"{prefix}_std"] = values.std(axis=1, ddof=0)
        df[f"{prefix}_range"] = values.max(axis=1) - values.min(axis=1)
        df[f"{prefix}_recent_minus_mean"] = values.iloc[:, 0] - values.mean(axis=1)
        df[f"{prefix}_slope"] = _row_slope(values)

    for lag in range(1, 8):
        cao = f"CaO_{lag}"
        sio2 = f"SiO2_{lag}"
        if cao in df.columns and sio2 in df.columns:
            df[f"burden_basicity_{lag}"] = _safe_ratio(df[cao], df[sio2])


def _add_slag_history_features(df: pd.DataFrame) -> None:
    for flag_index, lag in [(1, 2), (2, 3), (3, 4)]:
        cao = f"lab_CaO_{lag}"
        sio2 = f"lab_SiO2_{lag}"
        if cao not in df.columns or sio2 not in df.columns:
            continue
        ratio = _safe_ratio(df[cao], df[sio2])
        exist = f"exist_{flag_index}"
        if exist in df.columns:
            available = pd.to_numeric(df[exist], errors="coerce").fillna(0).eq(1)
            ratio = ratio.where(available)
        df[f"slag_basicity_{lag}"] = ratio


def _add_process_summary_features(df: pd.DataFrame) -> None:
    raw_process = set(process_columns(df))
    for prefix in PROCESS_PREFIXES:
        columns = sorted(
            [column for column in raw_process if re.fullmatch(rf"{re.escape(prefix)}_\d+", column)],
            key=lambda column: int(column.rsplit("_", 1)[1]),
        )
        if not columns:
            continue
        values = df[columns].apply(pd.to_numeric, errors="coerce")
        feature_prefix = f"process_summary_{prefix}"
        df[f"{feature_prefix}_mean"] = values.mean(axis=1)
        df[f"{feature_prefix}_min"] = values.min(axis=1)
        df[f"{feature_prefix}_max"] = values.max(axis=1)
        df[f"{feature_prefix}_std"] = values.std(axis=1, ddof=0)
        df[f"{feature_prefix}_range"] = values.max(axis=1) - values.min(axis=1)
        df[f"{feature_prefix}_recent_minus_mean"] = values.iloc[:, 0] - values.mean(axis=1)
        if values.shape[1] >= 2:
            df[f"{feature_prefix}_recent_minus_previous"] = values.iloc[:, 0] - values.iloc[:, 1]
        df[f"{feature_prefix}_slope"] = _row_slope(values)


def _row_slope(values: pd.DataFrame) -> pd.Series:
    x = np.arange(values.shape[1], dtype=float)
    centered = x - x.mean()
    denominator = float(np.sum(centered**2))
    if denominator == 0:
        return pd.Series(0.0, index=values.index)
    centered_values = values.sub(values.mean(axis=1), axis=0)
    return centered_values.mul(centered, axis=1).sum(axis=1) / denominator


def _safe_ratio(numerator: pd.Series, denominator: pd.Series) -> pd.Series:
    top = pd.to_numeric(numerator, errors="coerce")
    bottom = pd.to_numeric(denominator, errors="coerce")
    return top / bottom.where(bottom.abs() > 1e-12)


def _columns_with_prefix(df: pd.DataFrame, prefix: str) -> list[str]:
    return [column for column in df.columns if column.startswith(prefix)]


def _unique(columns: list[str]) -> list[str]:
    return list(dict.fromkeys(columns))
