from __future__ import annotations

import pandas as pd

from slag_prediction.rolling_experiments import _window_index


def test_rolling_window_keeps_only_latest_history() -> None:
    index = pd.Index(range(1000))

    assert _window_index(index, 400).equals(pd.Index(range(600, 1000)))
    assert _window_index(index, 1000).equals(index)
    assert _window_index(index, None).equals(index)
