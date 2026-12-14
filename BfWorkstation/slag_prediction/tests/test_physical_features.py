from __future__ import annotations

import numpy as np
import pandas as pd

from slag_prediction.physical_features import add_physical_features, candidate_feature_sets


def test_physical_features_include_burden_mean_and_basicity() -> None:
    df = pd.DataFrame(
        {
            **{f"CaO_{lag}": [40.0 + lag] for lag in range(1, 8)},
            **{f"SiO2_{lag}": [20.0] for lag in range(1, 8)},
        }
    )
    enriched = add_physical_features(df)

    assert np.isclose(enriched.loc[0, "burden_CaO_mean"], 44.0)
    assert np.isclose(enriched.loc[0, "burden_basicity_1"], 2.05)


def test_slag_basicity_respects_availability_flag() -> None:
    df = pd.DataFrame(
        {
            "lab_CaO_2": [40.0],
            "lab_SiO2_2": [20.0],
            "exist_1": [0],
        }
    )
    enriched = add_physical_features(df)

    assert pd.isna(enriched.loc[0, "slag_basicity_2"])


def test_candidate_feature_sets_exclude_current_targets() -> None:
    df = pd.DataFrame(
        {
            "lab_CaO_1": [40.0],
            "lab_CaO_2": [39.0],
            "exist_1": [1],
            "burden_CaO_mean": [10.0],
        }
    )
    feature_sets = candidate_feature_sets(df)

    assert all("lab_CaO_1" not in columns for columns in feature_sets.values())


def test_process_summary_uses_only_exported_turnover_values() -> None:
    df = pd.DataFrame(
        {
            "BlastTemperature_0": [1000.0],
            "BlastTemperature_1": [900.0],
            "BlastTemperature_2": [800.0],
        }
    )
    enriched = add_physical_features(df)

    assert enriched.loc[0, "process_summary_BlastTemperature_min"] == 800.0
    assert enriched.loc[0, "process_summary_BlastTemperature_max"] == 1000.0
    assert enriched.loc[0, "process_summary_BlastTemperature_recent_minus_previous"] == 100.0
