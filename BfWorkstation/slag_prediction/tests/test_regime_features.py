from __future__ import annotations

import pandas as pd

from slag_prediction.regime_analysis import build_fold_regime_features


def test_regime_features_flag_negative_interval_and_long_stop() -> None:
    df = pd.DataFrame(
        {
            "interval_1": [240.0, 600.0, 240.0],
            "interval_2": [240.0, 240.0, -1.0],
            "interval_3": [240.0, 240.0, 240.0],
        }
    )
    x = pd.DataFrame({"feature": [1.0, 1.0, 1.0]})
    burden = pd.DataFrame({"CaO_1": [1.0, 1.0, 1.0]})
    result = build_fold_regime_features(df, x, burden, pd.Index([0, 1]), 480)

    assert result.loc[1, "is_after_long_stop"] == 1
    assert result.loc[2, "has_negative_interval"] == 1
    assert "negative_interval_data_error" in result.loc[2, "caution_reasons"]
