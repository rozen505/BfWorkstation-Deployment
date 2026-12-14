from __future__ import annotations

import json
from dataclasses import dataclass

import numpy as np
import pandas as pd
from sklearn.base import BaseEstimator
from sklearn.impute import SimpleImputer
from sklearn.linear_model import ElasticNet, HuberRegressor, Ridge
from sklearn.pipeline import Pipeline
from sklearn.preprocessing import StandardScaler


@dataclass(frozen=True)
class ComponentSpec:
    family: str
    params: dict[str, float]
    correction_quantile: float
    residual_outlier_strategy: str

    @property
    def label(self) -> str:
        return json.dumps(
            {
                "family": self.family,
                "params": self.params,
                "correction_quantile": self.correction_quantile,
                "residual_outlier_strategy": self.residual_outlier_strategy,
            },
            sort_keys=True,
        )


class SingleTargetResidualModel:
    def __init__(self, estimator: BaseEstimator, spec: ComponentSpec):
        self.estimator = estimator
        self.spec = spec

    def fit(self, x: pd.DataFrame, residual: pd.Series, target: pd.Series) -> "SingleTargetResidualModel":
        residual_values = pd.to_numeric(residual, errors="coerce").to_numpy(dtype=float)
        target_values = pd.to_numeric(target, errors="coerce").to_numpy(dtype=float)
        valid = np.isfinite(residual_values) & np.isfinite(target_values)
        x_valid = x.loc[valid]
        residual_values = residual_values[valid]
        target_values = target_values[valid]

        self.residual_clip_low_, self.residual_clip_high_ = _residual_training_bounds(
            residual_values, self.spec.residual_outlier_strategy
        )
        fitted_residual = np.clip(residual_values, self.residual_clip_low_, self.residual_clip_high_)
        self.residual_mean_ = float(np.mean(fitted_residual))
        self.residual_std_ = float(np.std(fitted_residual)) or 1.0
        self.estimator.fit(x_valid, (fitted_residual - self.residual_mean_) / self.residual_std_)
        q = self.spec.correction_quantile
        self.correction_low_ = float(np.quantile(residual_values, q))
        self.correction_high_ = float(np.quantile(residual_values, 1.0 - q))
        self.target_low_ = float(np.quantile(target_values, 0.005))
        self.target_high_ = float(np.quantile(target_values, 0.995))
        return self

    def predict(self, x: pd.DataFrame, baseline: pd.Series) -> np.ndarray:
        correction = np.asarray(self.estimator.predict(x), dtype=float) * self.residual_std_ + self.residual_mean_
        correction = np.clip(correction, self.correction_low_, self.correction_high_)
        return np.clip(np.asarray(baseline, dtype=float) + correction, self.target_low_, self.target_high_)


def component_specs() -> dict[str, list[ComponentSpec]]:
    correction_quantiles = [0.01, 0.025]
    outlier_strategies = ["none", "winsor_1pct"]
    result: dict[str, list[ComponentSpec]] = {"ridge": [], "elastic_net": [], "huber": []}
    for quantile in correction_quantiles:
        for outlier in outlier_strategies:
            for alpha in [300.0, 1000.0]:
                result["ridge"].append(ComponentSpec("ridge", {"alpha": alpha}, quantile, outlier))
            for alpha, l1_ratio in [(0.01, 0.2), (0.05, 0.5)]:
                result["elastic_net"].append(
                    ComponentSpec("elastic_net", {"alpha": alpha, "l1_ratio": l1_ratio}, quantile, outlier)
                )
    for quantile in [0.01, 0.025]:
        for epsilon in [1.2, 1.35]:
            for alpha in [0.001]:
                result["huber"].append(
                    ComponentSpec("huber", {"epsilon": epsilon, "alpha": alpha}, quantile, "none")
                )
    return result


def build_component_estimator(spec: ComponentSpec) -> Pipeline:
    if spec.family == "ridge":
        model: BaseEstimator = Ridge(alpha=float(spec.params["alpha"]))
    elif spec.family == "elastic_net":
        model = ElasticNet(
            alpha=float(spec.params["alpha"]),
            l1_ratio=float(spec.params["l1_ratio"]),
            max_iter=10000,
            random_state=42,
        )
    elif spec.family == "huber":
        model = HuberRegressor(
            epsilon=float(spec.params["epsilon"]),
            alpha=float(spec.params["alpha"]),
            max_iter=300,
            tol=1e-4,
        )
    else:
        raise ValueError(f"Unknown component family: {spec.family}")
    return Pipeline(
        [
            ("imputer", SimpleImputer(strategy="median", add_indicator=True)),
            ("scale", StandardScaler()),
            ("model", model),
        ]
    )


def _residual_training_bounds(values: np.ndarray, strategy: str) -> tuple[float, float]:
    if strategy == "none":
        return -np.inf, np.inf
    if strategy == "winsor_1pct":
        return float(np.quantile(values, 0.01)), float(np.quantile(values, 0.99))
    raise ValueError(f"Unknown residual outlier strategy: {strategy}")
