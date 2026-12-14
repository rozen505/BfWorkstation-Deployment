from __future__ import annotations

import numpy as np
import pandas as pd

from .experiments import markdown_table


def run_temporal_conformal(
    component_predictions: pd.DataFrame,
    regimes: pd.DataFrame,
    targets: list[str],
) -> tuple[pd.DataFrame, pd.DataFrame, pd.DataFrame]:
    wide = _component_wide(component_predictions, targets)
    data = wide.merge(regimes, on=["row_index", "fold"], how="inner", validate="one_to_one")
    data["uncertainty_factor"] = uncertainty_factor(data)

    for target in targets:
        data[f"lower80_{target}"] = np.nan
        data[f"upper80_{target}"] = np.nan
        data[f"lower90_{target}"] = np.nan
        data[f"upper90_{target}"] = np.nan

    folds = sorted(data["fold"].unique())
    for fold in folds:
        calibration = data[data["fold"] < fold]
        evaluation_mask = data["fold"].eq(fold)
        if len(calibration) < 30:
            continue
        factor = data.loc[evaluation_mask, "uncertainty_factor"].to_numpy(dtype=float)
        for target in targets:
            calibration_error = (
                calibration[f"prediction_{target}"] - calibration[f"actual_{target}"]
            ).abs().to_numpy(dtype=float)
            normalized_score = calibration_error / calibration["uncertainty_factor"].to_numpy(dtype=float)
            q80 = conformal_quantile(normalized_score, 0.80)
            q90 = conformal_quantile(normalized_score, 0.90)
            prediction = data.loc[evaluation_mask, f"prediction_{target}"].to_numpy(dtype=float)
            data.loc[evaluation_mask, f"lower80_{target}"] = prediction - q80 * factor
            data.loc[evaluation_mask, f"upper80_{target}"] = prediction + q80 * factor
            data.loc[evaluation_mask, f"lower90_{target}"] = prediction - q90 * factor
            data.loc[evaluation_mask, f"upper90_{target}"] = prediction + q90 * factor

    metrics = interval_metrics(data, targets)
    calibration = final_calibration(data, targets)
    output_columns = [
        "row_index",
        "DateBeg",
        "fold",
        "regime",
        "is_caution",
        "caution_reasons",
        "uncertainty_factor",
    ]
    for target in targets:
        output_columns.extend(
            [
                f"actual_{target}",
                f"prediction_{target}",
                f"lower80_{target}",
                f"upper80_{target}",
                f"lower90_{target}",
                f"upper90_{target}",
            ]
        )
    return data[output_columns], metrics, calibration


def uncertainty_factor(data: pd.DataFrame) -> pd.Series:
    return (
        1.0
        + 0.75 * data["is_after_long_stop"].astype(float)
        + 0.50 * data["is_large_burden_change"].astype(float)
        + 2.00 * data["missing_features_ratio"].astype(float)
        + 1.50 * data["out_of_range_features_ratio"].astype(float)
        + 1.00 * data["has_negative_interval"].astype(float)
    )


def conformal_quantile(scores: np.ndarray, coverage: float) -> float:
    values = np.asarray(scores, dtype=float)
    values = values[np.isfinite(values)]
    if len(values) == 0:
        return np.nan
    probability = min(1.0, np.ceil((len(values) + 1) * coverage) / len(values))
    return float(np.quantile(values, probability, method="higher"))


def interval_metrics(data: pd.DataFrame, targets: list[str]) -> pd.DataFrame:
    masks = {
        "all": pd.Series(True, index=data.index),
        "normal": data["is_caution"].eq(0),
        "caution": data["is_caution"].eq(1),
        "large_burden_change": data["is_large_burden_change"].eq(1),
    }
    rows = []
    for regime, mask in masks.items():
        subset = data[mask]
        for target in targets:
            actual = subset[f"actual_{target}"]
            valid = actual.notna() & subset[f"lower80_{target}"].notna()
            if not valid.any():
                continue
            covered80 = actual[valid].between(
                subset.loc[valid, f"lower80_{target}"], subset.loc[valid, f"upper80_{target}"]
            )
            covered90 = actual[valid].between(
                subset.loc[valid, f"lower90_{target}"], subset.loc[valid, f"upper90_{target}"]
            )
            rows.append(
                {
                    "regime": regime,
                    "target": target,
                    "coverage80": float(covered80.mean()),
                    "coverage90": float(covered90.mean()),
                    "mean_width80": float(
                        (subset.loc[valid, f"upper80_{target}"] - subset.loc[valid, f"lower80_{target}"]).mean()
                    ),
                    "mean_width90": float(
                        (subset.loc[valid, f"upper90_{target}"] - subset.loc[valid, f"lower90_{target}"]).mean()
                    ),
                    "n": int(valid.sum()),
                    "first_calibrated_fold": int(subset.loc[valid, "fold"].min()),
                }
            )
    return pd.DataFrame(rows)


def final_calibration(data: pd.DataFrame, targets: list[str]) -> pd.DataFrame:
    rows = []
    factor = data["uncertainty_factor"].to_numpy(dtype=float)
    for target in targets:
        error = (data[f"prediction_{target}"] - data[f"actual_{target}"]).abs().to_numpy(dtype=float)
        score = error / factor
        rows.append(
            {
                "target": target,
                "raw_error_q80": float(np.quantile(error, 0.80)),
                "raw_error_q90": float(np.quantile(error, 0.90)),
                "normalized_conformal_q80": conformal_quantile(score, 0.80),
                "normalized_conformal_q90": conformal_quantile(score, 0.90),
                "calibration_rows": len(error),
            }
        )
    return pd.DataFrame(rows)


def render_uncertainty_summary(metrics: pd.DataFrame, calibration: pd.DataFrame) -> str:
    return "\n".join(
        [
            "# Этап 7. Интервалы неопределённости",
            "",
            "Интервалы fold 2–5 калибруются только по out-of-fold ошибкам более ранних временных блоков. Fold 1 не используется для оценки coverage, поскольку до него нет временно предшествующей калибровочной выборки.",
            "",
            "Адаптивный conformal score расширяет интервал после остановок, при резком изменении загрузки, пропусках, выходе за train-диапазон и ошибках интервала.",
            "",
            "## Проверка покрытия",
            "",
            markdown_table(metrics),
            "",
            "## Калибровка для итогового pipeline",
            "",
            markdown_table(calibration),
            "",
            "Статус `caution` и причины формируются независимо от фактического target и доступны в момент прогноза.",
            "",
        ]
    )


def history_predictions_to_component_long(
    predictions: pd.DataFrame,
    feature_set: str,
    targets: list[str],
) -> pd.DataFrame:
    selected = predictions[predictions["feature_set"] == feature_set].copy()
    rows = []
    for _, row in selected.iterrows():
        for target in targets:
            rows.append(
                {
                    "row_index": int(row["row_index"]),
                    "DateBeg": row["DateBeg"],
                    "fold": int(row["fold"]),
                    "target": target,
                    "actual": float(row[f"actual_{target}"]),
                    "component_composite": float(row[f"prediction_{target}"]),
                }
            )
    return pd.DataFrame(rows)


def _component_wide(predictions: pd.DataFrame, targets: list[str]) -> pd.DataFrame:
    filtered = predictions[predictions["target"].isin(targets)].copy()
    wide = filtered.pivot_table(
        index=["row_index", "DateBeg", "fold"],
        columns="target",
        values=["actual", "component_composite"],
        aggfunc="first",
    )
    wide.columns = [
        f"actual_{target}" if value == "actual" else f"prediction_{target}"
        for value, target in wide.columns
    ]
    return wide.reset_index()
