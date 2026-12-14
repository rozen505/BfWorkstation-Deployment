from __future__ import annotations

import re

import numpy as np
import pandas as pd

from .schema import FORBIDDEN_COLUMNS, OXIDES, PROCESS_PREFIXES, TARGETS


def add_derived_features(
    df: pd.DataFrame,
    delay_threshold_minutes: int = 120,
    shutdown_threshold_minutes: int = 480,
) -> pd.DataFrame:
    enriched = df.copy()
    for i in range(1, 4):
        column = f"interval_{i}"
        if column not in enriched.columns:
            continue
        values = pd.to_numeric(enriched[column], errors="coerce")
        enriched[f"is_delay_{i}"] = (values > delay_threshold_minutes).astype(int)
        enriched[f"is_shutdown_{i}"] = (values > shutdown_threshold_minutes).astype(int)
    return enriched


def lab_history_columns(df: pd.DataFrame) -> list[str]:
    columns: list[str] = []
    for lag in range(2, 5):
        columns.extend([f"lab_{oxide}_{lag}" for oxide in OXIDES if f"lab_{oxide}_{lag}" in df.columns])
    columns.extend([f"exist_{i}" for i in range(1, 4) if f"exist_{i}" in df.columns])
    columns.extend([f"interval_{i}" for i in range(1, 4) if f"interval_{i}" in df.columns])
    columns.extend([f"is_delay_{i}" for i in range(1, 4) if f"is_delay_{i}" in df.columns])
    columns.extend([f"is_shutdown_{i}" for i in range(1, 4) if f"is_shutdown_{i}" in df.columns])
    return columns


def burden_oxide_columns(df: pd.DataFrame) -> list[str]:
    columns: list[str] = []
    for lag in range(1, 8):
        for oxide in OXIDES:
            column = f"{oxide}_{lag}"
            if column in df.columns:
                columns.append(column)
    return columns


def process_columns(df: pd.DataFrame) -> list[str]:
    result = []
    for column in df.columns:
        if any(column.startswith(prefix + "_") for prefix in PROCESS_PREFIXES):
            result.append(column)
    return result


def si_history_columns(df: pd.DataFrame) -> list[str]:
    return [column for column in ["Si2", "Si3", "Si4"] if column in df.columns]


def available_feature_sets(df: pd.DataFrame, include_process: bool = False) -> dict[str, list[str]]:
    enriched_cols = set(df.columns)
    slag = lab_history_columns(df)
    burden = burden_oxide_columns(df)
    process = process_columns(df) if include_process else []
    si_history = si_history_columns(df)

    feature_sets = {
        "slag_history": slag,
        "burden_only": burden,
        "slag_history_plus_burden": slag + burden,
    }
    if si_history:
        feature_sets["slag_history_plus_si_history"] = slag + si_history
    if process:
        feature_sets["process_only"] = process
        feature_sets["slag_history_plus_process"] = slag + process
        feature_sets["slag_history_plus_burden_plus_process"] = slag + burden + process

    return {
        name: leakage_guard([col for col in columns if col in enriched_cols])
        for name, columns in feature_sets.items()
    }


def leakage_guard(columns: list[str], forbidden: list[str] | None = None) -> list[str]:
    forbidden_set = set(forbidden or FORBIDDEN_COLUMNS)
    guarded = []
    for column in columns:
        if column in forbidden_set:
            continue
        if column in TARGETS:
            continue
        if re.fullmatch(r"sum_(major|minor)", column):
            continue
        guarded.append(column)
    return guarded


def apply_lag_availability(df: pd.DataFrame, x: pd.DataFrame) -> pd.DataFrame:
    prepared = x.copy()
    for flag_index, lag in [(1, 2), (2, 3), (3, 4)]:
        exist = f"exist_{flag_index}"
        if exist not in df.columns:
            continue
        available = pd.to_numeric(df[exist], errors="coerce").fillna(0).eq(1)
        for oxide in OXIDES:
            column = f"lab_{oxide}_{lag}"
            if column in prepared.columns:
                values = pd.to_numeric(prepared[column], errors="coerce")
                prepared[column] = values.where(available & values.ne(0), np.nan)
    return prepared
