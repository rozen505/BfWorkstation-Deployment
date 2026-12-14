from __future__ import annotations

import numpy as np
import pandas as pd

from slag_prediction.uncertainty import conformal_quantile, uncertainty_factor


def test_caution_conditions_widen_uncertainty_factor() -> None:
    data = pd.DataFrame(
        {
            "is_after_long_stop": [0, 1],
            "is_large_burden_change": [0, 1],
            "missing_features_ratio": [0.0, 0.1],
            "out_of_range_features_ratio": [0.0, 0.2],
            "has_negative_interval": [0, 0],
        }
    )
    factor = uncertainty_factor(data)

    assert factor.iloc[0] == 1.0
    assert factor.iloc[1] > factor.iloc[0]


def test_conformal_quantile_is_at_least_empirical_quantile() -> None:
    scores = np.arange(1, 101, dtype=float)

    assert conformal_quantile(scores, 0.9) >= np.quantile(scores, 0.9)
