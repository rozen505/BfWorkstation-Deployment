from __future__ import annotations

import numpy as np
import pandas as pd

from slag_prediction.component_models import ComponentSpec, SingleTargetResidualModel, build_component_estimator


def test_single_target_model_bounds_residual_correction() -> None:
    x = pd.DataFrame({"feature": np.linspace(0, 1, 50)})
    baseline = pd.Series(np.full(50, 40.0))
    target = baseline + np.linspace(-1.0, 1.0, 50)
    residual = target - baseline
    spec = ComponentSpec("ridge", {"alpha": 1000.0}, 0.05, "winsor_1pct")
    model = SingleTargetResidualModel(build_component_estimator(spec), spec).fit(x, residual, target)

    prediction = model.predict(x, baseline)
    correction = prediction - baseline.to_numpy()
    assert correction.min() >= model.correction_low_ - 1e-12
    assert correction.max() <= model.correction_high_ + 1e-12
