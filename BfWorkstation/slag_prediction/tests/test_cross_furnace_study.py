from __future__ import annotations

import numpy as np
import pandas as pd

from slag_prediction.config import ProjectConfig, SplitConfig, WalkForwardConfig
from slag_prediction.cross_furnace_study import run_cross_furnace_study
from slag_prediction.schema import FORBIDDEN_COLUMNS, TARGETS, TIME_COLUMN


def _frame(offset: float, rows: int = 80) -> pd.DataFrame:
    position = np.arange(rows, dtype=float)
    frame = pd.DataFrame(
        {
            "DateBeg": pd.date_range("2025-01-01", periods=rows, freq="4h"),
            "interval_1": 240.0,
            "interval_2": 240.0,
            "interval_3": 240.0,
            "exist_1": 1,
            "exist_2": 1,
            "exist_3": 1,
            "lab_CaO_1": 40.0 + offset + 0.4 * np.sin(position / 6.0),
            "lab_SiO2_1": 41.5 - 0.2 * np.sin(position / 8.0),
            "lab_Al2O3_1": 7.8 + 0.1 * np.cos(position / 7.0),
            "lab_MgO_1": 8.5 + 0.1 * np.sin(position / 9.0),
        }
    )
    for lag in range(2, 5):
        shift = lag - 1
        for oxide in ("CaO", "SiO2", "Al2O3", "MgO"):
            frame[f"lab_{oxide}_{lag}"] = frame[f"lab_{oxide}_1"].shift(
                shift, fill_value=frame[f"lab_{oxide}_1"].iloc[0] - 0.2
            )
    for lag in range(1, 8):
        frame[f"CaO_{lag}"] = 800.0 + offset * 10.0 + lag
        frame[f"SiO2_{lag}"] = 1000.0 + lag
        frame[f"Al2O3_{lag}"] = 180.0 + lag
        frame[f"MgO_{lag}"] = 120.0 + lag
    return frame


def _config() -> ProjectConfig:
    return ProjectConfig(
        targets=TARGETS,
        forbidden_columns=FORBIDDEN_COLUMNS,
        time_column=TIME_COLUMN,
        split=SplitConfig(),
        walk_forward=WalkForwardConfig(
            n_splits=2,
            min_train_fraction=0.5,
            tuning_fraction=0.2,
        ),
        ridge_alphas=[1.0, 10.0],
    )


def test_cross_furnace_study_produces_local_pooled_and_transfer_metrics() -> None:
    result = run_cross_furnace_study(_frame(0.0), _frame(0.5), _config())

    assert result.summary["schema_equal"] is True
    assert set(result.pooled_metrics["model"]) == {
        "last_available_slag",
        "local_ridge",
        "pooled_ridge_with_furnace_indicator",
    }
    assert set(result.transfer_metrics["target_furnace"]) == {
        "furnace_1",
        "furnace_2",
    }
    transfer_dates = pd.to_datetime(result.transfer_predictions["DateBeg"])
    transfer_cutoffs = pd.to_datetime(
        result.transfer_predictions["training_cutoff"]
    )
    assert transfer_cutoffs.lt(transfer_dates).all()
    assert result.transfer_predictions["fold"].nunique() == 2
    assert set(result.pooled_bootstrap["target_furnace"]) == {
        "furnace_1",
        "furnace_2",
    }
    assert result.experimental_bundle.metadata["operating_mode"] == "research_only"


def test_cross_furnace_study_rejects_schema_mismatch() -> None:
    furnace_2 = _frame(0.5).drop(columns=["MgO_7"])

    try:
        run_cross_furnace_study(_frame(0.0), furnace_2, _config())
    except ValueError as error:
        assert "schemas differ" in str(error)
    else:
        raise AssertionError("Expected schema mismatch to fail")
