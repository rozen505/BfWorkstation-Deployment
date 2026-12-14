from __future__ import annotations

import numpy as np
import pandas as pd

from slag_prediction.cleaning_quality import (
    build_cleaning_audit,
    fit_cleaning_thresholds,
)
from slag_prediction.schema import OXIDES


def test_audit_normalizes_targets_and_preserves_input() -> None:
    frame = _sample_frame(40)
    original = frame.copy(deep=True)

    thresholds = fit_cleaning_thresholds(frame)
    audit = build_cleaning_audit(frame, thresholds)

    pd.testing.assert_frame_equal(frame, original)
    assert np.allclose(
        audit["normalized_sum_major"], thresholds.reference_sum, atol=1e-9
    )
    assert np.allclose(
        audit["slag_basicity"],
        audit["normalized_CaO"] / audit["normalized_SiO2"],
        atol=1e-9,
    )


def test_recommended_mask_requires_hard_error_or_test_consensus() -> None:
    frame = _sample_frame(60)
    frame.loc[10, "lab_CaO_1"] = 55.0
    frame.loc[10, "lab_SiO2_1"] = 25.0
    frame.loc[10, "lab_Al2O3_1"] = 15.0
    frame.loc[10, "lab_MgO_1"] = 10.0

    audit = build_cleaning_audit(frame)

    assert audit.loc[10, "hard_invalid"]
    assert audit.loc[10, "exclude_recommended"]
    assert set(audit["recommended_action"]).issubset(
        {"keep", "manual_review", "exclude_candidate", "exclude_hard"}
    )


def test_sum_boundaries_are_stable_and_not_hard_invalid() -> None:
    frame = _sample_frame(60)
    frame.loc[10, ["lab_CaO_1", "lab_SiO2_1", "lab_Al2O3_1", "lab_MgO_1"]] = [
        40.1,
        40.2,
        9.7,
        10.0,
    ]

    audit = build_cleaning_audit(frame)

    assert audit.loc[10, "slag_sum_major"] == 100.0
    assert not audit.loc[10, "sum_physical_warning"]
    assert not audit.loc[10, "hard_invalid"]


def test_current_analysis_duplicated_as_available_history_is_hard_invalid() -> None:
    frame = _sample_frame(60)
    frame["exist_1"] = 1
    for oxide in OXIDES:
        frame[f"lab_{oxide}_2"] = frame[f"lab_{oxide}_1"] + 0.3
    for oxide in OXIDES:
        frame.loc[10, f"lab_{oxide}_2"] = frame.loc[10, f"lab_{oxide}_1"]

    audit = build_cleaning_audit(frame)

    assert audit.loc[10, "current_history_duplicate"]
    assert audit.loc[10, "hard_invalid"]
    assert audit.loc[10, "exclude_recommended"]


def _sample_frame(rows: int) -> pd.DataFrame:
    x = np.arange(rows, dtype=float)
    frame = pd.DataFrame(
        {
            "DateBeg": pd.date_range("2025-01-01", periods=rows, freq="4h"),
            "lab_CaO_1": 39.0 + 0.2 * np.sin(x / 4),
            "lab_SiO2_1": 40.0 + 0.2 * np.cos(x / 5),
            "lab_Al2O3_1": 8.0 + 0.05 * np.sin(x / 3),
            "lab_MgO_1": 10.0 + 0.05 * np.cos(x / 6),
        }
    )
    for lag in range(1, 8):
        frame[f"CaO_{lag}"] = 39000.0 + lag * 20 + x
        frame[f"SiO2_{lag}"] = 41000.0 + lag * 15 + x
        for oxide in ("Al2O3", "MgO"):
            frame[f"{oxide}_{lag}"] = 8000.0 + lag * 10 + x
    assert all(f"lab_{oxide}_1" in frame for oxide in OXIDES)
    return frame
