from __future__ import annotations

from dataclasses import dataclass

import numpy as np
import pandas as pd


@dataclass
class FitState:
    x_median: np.ndarray
    x_mean: np.ndarray
    x_std: np.ndarray
    y_mean: np.ndarray
    coef: np.ndarray


class StandardizedRidge:
    def __init__(self, alpha: float = 1.0):
        self.alpha = float(alpha)
        self.state: FitState | None = None

    def fit(self, x: pd.DataFrame, y: pd.DataFrame) -> "StandardizedRidge":
        x_arr = np.asarray(x, dtype=float)
        y_arr = np.asarray(y, dtype=float)

        x_median = np.nanmedian(x_arr, axis=0)
        x_median = np.where(np.isfinite(x_median), x_median, 0.0)
        x_filled = np.where(np.isfinite(x_arr), x_arr, x_median)

        x_mean = np.mean(x_filled, axis=0)
        x_std = np.std(x_filled, axis=0)
        x_std = np.where(x_std == 0, 1.0, x_std)
        x_scaled = (x_filled - x_mean) / x_std

        y_mean = np.nanmean(y_arr, axis=0)
        y_filled = np.where(np.isfinite(y_arr), y_arr, y_mean)
        y_centered = y_filled - y_mean

        xtx = x_scaled.T @ x_scaled
        penalty = self.alpha * np.eye(xtx.shape[0])
        coef = np.linalg.solve(xtx + penalty, x_scaled.T @ y_centered)
        self.state = FitState(x_median=x_median, x_mean=x_mean, x_std=x_std, y_mean=y_mean, coef=coef)
        return self

    def predict(self, x: pd.DataFrame) -> np.ndarray:
        if self.state is None:
            raise RuntimeError("Model is not fitted")
        x_arr = np.asarray(x, dtype=float)
        x_filled = np.where(np.isfinite(x_arr), x_arr, self.state.x_median)
        x_scaled = (x_filled - self.state.x_mean) / self.state.x_std
        return x_scaled @ self.state.coef + self.state.y_mean


class TrainMeanBaseline:
    def __init__(self):
        self.mean_: np.ndarray | None = None

    def fit(self, y: pd.DataFrame) -> "TrainMeanBaseline":
        self.mean_ = np.asarray(y, dtype=float).mean(axis=0)
        return self

    def predict(self, n_rows: int) -> np.ndarray:
        if self.mean_ is None:
            raise RuntimeError("Baseline is not fitted")
        return np.tile(self.mean_, (n_rows, 1))


def last_available_slag_prediction(
    df: pd.DataFrame,
    targets: list[str],
    fallback: pd.Series | None = None,
) -> pd.DataFrame:
    values = {}
    for target in targets:
        base = target.removeprefix("lab_").rsplit("_", 1)[0]
        prediction = pd.Series(np.nan, index=df.index, dtype=float)
        for flag_index, lag in [(1, 2), (2, 3), (3, 4)]:
            previous = f"lab_{base}_{lag}"
            exist = f"exist_{flag_index}"
            if previous not in df.columns:
                continue
            previous_values = pd.to_numeric(df[previous], errors="coerce")
            if exist in df.columns:
                available = pd.to_numeric(df[exist], errors="coerce").fillna(0).eq(1)
            else:
                available = previous_values.notna() & previous_values.ne(0)
            mask = prediction.isna() & available & previous_values.notna() & previous_values.ne(0)
            prediction.loc[mask] = previous_values.loc[mask]
        if fallback is not None and target in fallback.index:
            prediction = prediction.fillna(float(fallback[target]))
        values[target] = prediction
    return pd.DataFrame(values, index=df.index)


def previous_three_mean_prediction(
    df: pd.DataFrame,
    targets: list[str],
    fallback: pd.Series | None = None,
) -> pd.DataFrame:
    values = {}
    for target in targets:
        base = target.removeprefix("lab_").rsplit("_", 1)[0]
        available_values = []
        for flag_index, lag in [(1, 2), (2, 3), (3, 4)]:
            column = f"lab_{base}_{lag}"
            if column not in df.columns:
                continue
            previous = pd.to_numeric(df[column], errors="coerce").replace(0, np.nan)
            exist = f"exist_{flag_index}"
            if exist in df.columns:
                is_available = pd.to_numeric(df[exist], errors="coerce").fillna(0).eq(1)
                previous = previous.where(is_available)
            available_values.append(previous.rename(column))
        if available_values:
            prediction = pd.concat(available_values, axis=1).mean(axis=1)
        else:
            prediction = pd.Series(np.nan, index=df.index, dtype=float)
        if fallback is not None and target in fallback.index:
            prediction = prediction.fillna(float(fallback[target]))
        values[target] = prediction
    return pd.DataFrame(values, index=df.index)
