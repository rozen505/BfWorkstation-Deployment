from __future__ import annotations

import numpy as np
import pandas as pd


def regression_metrics(y_true: pd.DataFrame | np.ndarray, y_pred: pd.DataFrame | np.ndarray, targets: list[str]) -> pd.DataFrame:
    true = np.asarray(y_true, dtype=float)
    pred = np.asarray(y_pred, dtype=float)
    rows = []
    for i, target in enumerate(targets):
        yt = true[:, i]
        yp = pred[:, i]
        mask = np.isfinite(yt) & np.isfinite(yp)
        yt = yt[mask]
        yp = yp[mask]
        if yt.size == 0:
            rows.append({"target": target, "mae": np.nan, "rmse": np.nan, "r2": np.nan, "n": 0})
            continue
        error = yp - yt
        mae = float(np.mean(np.abs(error)))
        rmse = float(np.sqrt(np.mean(error ** 2)))
        denom = float(np.sum((yt - np.mean(yt)) ** 2))
        r2 = np.nan if denom == 0 else float(1.0 - np.sum(error ** 2) / denom)
        rows.append({"target": target, "mae": mae, "rmse": rmse, "r2": r2, "n": int(yt.size)})
    return pd.DataFrame(rows)


def summarize_metric_table(metrics: pd.DataFrame, model_name: str, split_name: str, feature_set: str) -> pd.DataFrame:
    result = metrics.copy()
    result.insert(0, "feature_set", feature_set)
    result.insert(0, "split", split_name)
    result.insert(0, "model", model_name)
    return result


def mean_row(metrics: pd.DataFrame, model_name: str, split_name: str, feature_set: str) -> dict[str, object]:
    return {
        "model": model_name,
        "split": split_name,
        "feature_set": feature_set,
        "target": "mean",
        "mae": float(metrics["mae"].mean()),
        "rmse": float(metrics["rmse"].mean()),
        "r2": float(metrics["r2"].mean()),
        "n": int(metrics["n"].min()) if not metrics.empty else 0,
    }

