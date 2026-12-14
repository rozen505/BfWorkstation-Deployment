from __future__ import annotations

import pandas as pd

from slag_prediction.feature_groups import apply_lag_availability, leakage_guard
from slag_prediction.models import last_available_slag_prediction, previous_three_mean_prediction
from slag_prediction.validation import nested_expanding_walk_forward_splits


def test_leakage_guard_removes_current_output_fields() -> None:
    columns = ["lab_CaO_1", "sum_major", "Si", "lab_CaO_2", "CaO_1"]
    assert leakage_guard(columns) == ["lab_CaO_2", "CaO_1"]


def test_last_available_slag_respects_exist_flags() -> None:
    df = pd.DataFrame(
        {
            "lab_CaO_2": [0.0, 39.0],
            "lab_CaO_3": [38.0, 37.0],
            "lab_CaO_4": [36.0, 35.0],
            "exist_1": [0, 1],
            "exist_2": [1, 1],
            "exist_3": [1, 1],
        }
    )
    pred = last_available_slag_prediction(df, ["lab_CaO_1"])
    assert pred["lab_CaO_1"].tolist() == [38.0, 39.0]


def test_previous_three_mean_respects_exist_flags() -> None:
    df = pd.DataFrame(
        {
            "lab_CaO_2": [99.0],
            "lab_CaO_3": [38.0],
            "lab_CaO_4": [36.0],
            "exist_1": [0],
            "exist_2": [1],
            "exist_3": [1],
        }
    )
    pred = previous_three_mean_prediction(df, ["lab_CaO_1"])
    assert pred.loc[0, "lab_CaO_1"] == 37.0


def test_apply_lag_availability_masks_unavailable_zeroes() -> None:
    df = pd.DataFrame({"exist_1": [0, 1], "lab_CaO_2": [0.0, 39.0]})
    x = pd.DataFrame({"lab_CaO_2": [0.0, 39.0]})
    prepared = apply_lag_availability(df, x)
    assert pd.isna(prepared.loc[0, "lab_CaO_2"])
    assert prepared.loc[1, "lab_CaO_2"] == 39.0


def test_nested_walk_forward_keeps_tuning_and_evaluation_in_the_future() -> None:
    df = pd.DataFrame({"value": range(100)})
    folds = nested_expanding_walk_forward_splits(df, n_splits=5, min_train_fraction=0.5, tuning_fraction=0.2)

    assert len(folds) == 5
    for fold in folds:
        assert fold.tuning_train.max() < fold.tuning_validation.min()
        assert fold.tuning_validation.max() < fold.evaluation.min()
        assert fold.train.max() < fold.evaluation.min()


def test_nested_walk_forward_rejects_oversized_tuning_block() -> None:
    df = pd.DataFrame({"value": range(100)})
    try:
        nested_expanding_walk_forward_splits(df, tuning_fraction=0.5)
    except ValueError as error:
        assert "tuning_fraction" in str(error)
    else:
        raise AssertionError("Expected invalid tuning_fraction to be rejected")
