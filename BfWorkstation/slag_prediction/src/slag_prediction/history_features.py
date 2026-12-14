from __future__ import annotations

import numpy as np
import pandas as pd

from .schema import OXIDES


HISTORY_GROUP_PREFIXES = {
    "central": "history_central_",
    "variability": "history_variability_",
    "dynamics": "history_dynamics_",
    "interaction": "history_interaction_",
}


def add_extended_history_features(df: pd.DataFrame) -> pd.DataFrame:
    enriched = df.copy()
    interval = pd.to_numeric(enriched.get("interval_1"), errors="coerce")
    for oxide in OXIDES:
        values = _available_history(enriched, oxide, max_items=5)
        if not values:
            continue
        frame = pd.concat(values, axis=1)
        _add_window_features(enriched, oxide, frame, 2)
        _add_window_features(enriched, oxide, frame, 3)
        if frame.shape[1] >= 5:
            _add_window_features(enriched, oxide, frame, 5)

        if frame.shape[1] >= 2:
            enriched[f"history_dynamics_{oxide}_last_change"] = frame.iloc[:, 0] - frame.iloc[:, 1]
        if frame.shape[1] >= 3:
            mean3 = frame.iloc[:, :3].mean(axis=1)
            trend3 = _chronological_slope(frame.iloc[:, :3])
            enriched[f"history_dynamics_{oxide}_last_minus_mean3"] = frame.iloc[:, 0] - mean3
            enriched[f"history_dynamics_{oxide}_trend3"] = trend3
            enriched[f"history_interaction_{oxide}_trend3_interval"] = trend3 * interval
    return enriched


def history_feature_groups(df: pd.DataFrame) -> dict[str, list[str]]:
    return {
        group: [column for column in df.columns if column.startswith(prefix)]
        for group, prefix in HISTORY_GROUP_PREFIXES.items()
    }


def history_availability(df: pd.DataFrame) -> pd.DataFrame:
    rows = []
    for oxide in OXIDES:
        available = [lag for lag in range(2, 7) if f"lab_{oxide}_{lag}" in df.columns]
        rows.append(
            {
                "oxide": oxide,
                "available_previous_analyses": len(available),
                "available_lag_columns": ",".join(f"lab_{oxide}_{lag}" for lag in available),
                "window_5_available": len(available) >= 5,
            }
        )
    return pd.DataFrame(rows)


def _available_history(df: pd.DataFrame, oxide: str, max_items: int) -> list[pd.Series]:
    result = []
    for position, lag in enumerate(range(2, 2 + max_items), start=1):
        column = f"lab_{oxide}_{lag}"
        if column not in df.columns:
            continue
        values = pd.to_numeric(df[column], errors="coerce").replace(0, np.nan)
        exist = f"exist_{position}"
        if exist in df.columns:
            available = pd.to_numeric(df[exist], errors="coerce").fillna(0).eq(1)
            values = values.where(available)
        result.append(values.rename(column))
    return result


def _add_window_features(df: pd.DataFrame, oxide: str, history: pd.DataFrame, window: int) -> None:
    if history.shape[1] < window:
        return
    values = history.iloc[:, :window]
    df[f"history_central_{oxide}_mean{window}"] = values.mean(axis=1)
    if window >= 3:
        std = values.std(axis=1, ddof=0)
        mean = values.mean(axis=1)
        df[f"history_variability_{oxide}_std{window}"] = std
        df[f"history_variability_{oxide}_min{window}"] = values.min(axis=1)
        df[f"history_variability_{oxide}_max{window}"] = values.max(axis=1)
        df[f"history_variability_{oxide}_range{window}"] = values.max(axis=1) - values.min(axis=1)
        df[f"history_variability_{oxide}_stable{window}"] = (std / mean.abs().clip(lower=1e-6) < 0.02).astype(float)
        df[f"history_dynamics_{oxide}_trend{window}"] = _chronological_slope(values)


def _chronological_slope(newest_first: pd.DataFrame) -> pd.Series:
    chronological = newest_first.iloc[:, ::-1]
    x = np.arange(chronological.shape[1], dtype=float)
    centered_x = x - x.mean()
    denominator = float(np.sum(centered_x**2))
    centered_y = chronological.sub(chronological.mean(axis=1), axis=0)
    return centered_y.mul(centered_x, axis=1).sum(axis=1) / denominator
