from __future__ import annotations

import numpy as np
import pandas as pd

from slag_prediction.history_features import add_extended_history_features, history_feature_groups


def test_history_features_use_only_previous_labs() -> None:
    df = pd.DataFrame(
        {
            "lab_CaO_1": [999.0],
            "lab_CaO_2": [40.0],
            "lab_CaO_3": [39.0],
            "lab_CaO_4": [38.0],
            "exist_1": [1],
            "exist_2": [1],
            "exist_3": [1],
            "interval_1": [240.0],
        }
    )
    enriched = add_extended_history_features(df)

    assert np.isclose(enriched.loc[0, "history_central_CaO_mean3"], 39.0)
    assert np.isclose(enriched.loc[0, "history_dynamics_CaO_last_change"], 1.0)
    assert all("lab_CaO_1" not in column for columns in history_feature_groups(enriched).values() for column in columns)


def test_unavailable_history_is_masked() -> None:
    df = pd.DataFrame(
        {
            "lab_CaO_2": [40.0],
            "lab_CaO_3": [39.0],
            "lab_CaO_4": [38.0],
            "exist_1": [0],
            "exist_2": [1],
            "exist_3": [1],
            "interval_1": [240.0],
        }
    )
    enriched = add_extended_history_features(df)

    assert np.isclose(enriched.loc[0, "history_central_CaO_mean3"], 38.5)
