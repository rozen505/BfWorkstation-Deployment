from __future__ import annotations

import numpy as np
import pandas as pd

from slag_prediction.operating_regimes import (
    REGIME_ORDER,
    add_regime_indicators,
    build_operating_features,
    classify_operating_regimes,
)


def test_operating_features_use_release_history() -> None:
    gaps = [180] * 20 + [240] * 20 + [420] * 20
    dates = pd.Series(pd.Timestamp("2025-01-01") + pd.to_timedelta(np.cumsum(gaps), unit="m"))
    frame = pd.DataFrame({"DateBeg": dates})

    operating = build_operating_features(frame, "DateBeg")
    regimes, limits = classify_operating_regimes(operating, frame.index[:50])

    assert limits[0] < limits[1]
    assert regimes.iloc[15] == "high_productivity"
    assert regimes.iloc[-1] == "quiet_operation"


def test_regime_indicators_have_stable_columns() -> None:
    x = pd.DataFrame({"feature": [1.0, 2.0, 3.0]})
    regimes = pd.Series(REGIME_ORDER, dtype="string")

    enriched = add_regime_indicators(x, regimes)

    assert list(enriched.columns[-3:]) == [
        f"operating_regime_{regime}" for regime in REGIME_ORDER
    ]
    assert enriched.iloc[:, -3:].sum(axis=1).eq(1.0).all()
