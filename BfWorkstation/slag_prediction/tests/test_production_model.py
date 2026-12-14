from __future__ import annotations

import numpy as np
import pandas as pd

from slag_prediction.advanced_models import CandidateSpec
from slag_prediction.production import SlagPredictionBundle, fit_production_bundle
from slag_prediction.schema import OXIDES, TARGETS


def test_production_bundle_round_trip_and_prediction(tmp_path) -> None:
    rng = np.random.default_rng(42)
    n = 80
    data: dict[str, object] = {
        "DateBeg": pd.date_range("2025-01-01", periods=n, freq="4h"),
        "exist_1": np.ones(n),
        "exist_2": np.ones(n),
        "exist_3": np.ones(n),
        "interval_1": np.full(n, 240.0),
        "interval_2": np.full(n, 240.0),
        "interval_3": np.full(n, 240.0),
    }
    centers = {"CaO": 40.0, "SiO2": 41.0, "Al2O3": 8.0, "MgO": 9.0}
    for oxide in OXIDES:
        current = centers[oxide] + rng.normal(0, 0.3, n)
        data[f"lab_{oxide}_1"] = current
        for lag in range(2, 5):
            data[f"lab_{oxide}_{lag}"] = current + rng.normal(0, 0.2, n)
        for lag in range(1, 8):
            data[f"{oxide}_{lag}"] = centers[oxide] * 10 + rng.normal(0, 1.0, n)
    df = pd.DataFrame(data)
    error = pd.Series(0.5, index=TARGETS)
    bundle = fit_production_bundle(
        df,
        targets=TARGETS,
        feature_set="slag_burden_full",
        spec=CandidateSpec("ridge", {"alpha": 1000.0}),
        error_q80=error,
        error_q90=error * 1.5,
    )

    model_path = tmp_path / "model.joblib"
    bundle.save(str(model_path))
    restored = SlagPredictionBundle.load(str(model_path))
    prediction = restored.predict(df.tail(5).reset_index(drop=True))

    assert len(prediction) == 5
    assert prediction["prediction_status"].isin(["normal", "caution"]).all()
    assert "caution_reasons" in prediction.columns
    assert all(f"lower90_{oxide}" in prediction.columns for oxide in OXIDES)
    assert prediction[[f"prediction_{oxide}" for oxide in OXIDES]].notna().all().all()
    assert prediction[[f"lower80_{oxide}" for oxide in OXIDES]].le(
        prediction[[f"upper80_{oxide}" for oxide in OXIDES]].to_numpy()
    ).all().all()
