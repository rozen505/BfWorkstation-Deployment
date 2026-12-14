from __future__ import annotations

import numpy as np
import pandas as pd

from slag_prediction.burden_alignment import AlignmentVariant, apply_burden_alignment


def test_shift_alignment_uses_only_previous_rows() -> None:
    df = pd.DataFrame({"CaO_1": [10.0, 20.0, 30.0]})
    result = apply_burden_alignment(df, AlignmentVariant("shift_1", {1: 1.0}))

    assert pd.isna(result.loc[0, "CaO_1"])
    assert result.loc[1, "CaO_1"] == 10.0
    assert result.loc[2, "CaO_1"] == 20.0


def test_weighted_alignment_renormalizes_available_past() -> None:
    df = pd.DataFrame({"CaO_1": [10.0, 20.0, 30.0, 40.0]})
    variant = AlignmentVariant("weighted", {1: 0.5, 2: 0.3, 3: 0.2})
    result = apply_burden_alignment(df, variant)

    assert np.isclose(result.loc[1, "CaO_1"], 10.0)
    assert np.isclose(result.loc[3, "CaO_1"], 0.5 * 30.0 + 0.3 * 20.0 + 0.2 * 10.0)
