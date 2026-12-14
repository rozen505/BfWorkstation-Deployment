from __future__ import annotations

import json
from dataclasses import dataclass

import numpy as np
import pandas as pd
from sklearn.base import BaseEstimator, RegressorMixin, clone
from sklearn.cross_decomposition import PLSRegression
from sklearn.ensemble import HistGradientBoostingRegressor
from sklearn.impute import SimpleImputer
from sklearn.linear_model import MultiTaskElasticNet, Ridge
from sklearn.multioutput import MultiOutputRegressor
from sklearn.neural_network import MLPRegressor
from sklearn.pipeline import Pipeline
from sklearn.preprocessing import RobustScaler, StandardScaler


@dataclass(frozen=True)
class CandidateSpec:
    family: str
    params: dict[str, object]

    @property
    def label(self) -> str:
        return f"{self.family}:{json.dumps(self.params, sort_keys=True, separators=(',', ':'))}"


class TargetScaledRegressor(BaseEstimator, RegressorMixin):
    def __init__(self, estimator: BaseEstimator):
        self.estimator = estimator

    def fit(self, x: pd.DataFrame | np.ndarray, y: pd.DataFrame | np.ndarray) -> "TargetScaledRegressor":
        y_array = np.asarray(y, dtype=float)
        self.y_mean_ = np.nanmean(y_array, axis=0)
        self.y_std_ = np.nanstd(y_array, axis=0)
        self.y_std_ = np.where(self.y_std_ > 1e-12, self.y_std_, 1.0)
        scaled = (y_array - self.y_mean_) / self.y_std_
        self.estimator_ = clone(self.estimator)
        self.estimator_.fit(x, scaled)
        return self

    def predict(self, x: pd.DataFrame | np.ndarray) -> np.ndarray:
        prediction = np.asarray(self.estimator_.predict(x), dtype=float)
        if prediction.ndim == 1:
            prediction = prediction.reshape(-1, 1)
        return prediction * self.y_std_ + self.y_mean_


class ResidualCorrectionModel:
    def __init__(self, estimator: BaseEstimator, correction_quantile: float = 0.01, target_quantile: float = 0.005):
        self.estimator = estimator
        self.correction_quantile = correction_quantile
        self.target_quantile = target_quantile

    def fit(
        self,
        x: pd.DataFrame,
        residual: pd.DataFrame,
        absolute_target: pd.DataFrame,
    ) -> "ResidualCorrectionModel":
        residual_array = np.asarray(residual, dtype=float)
        target_array = np.asarray(absolute_target, dtype=float)
        self.estimator.fit(x, residual_array)
        self.correction_low_ = np.nanquantile(residual_array, self.correction_quantile, axis=0)
        self.correction_high_ = np.nanquantile(residual_array, 1.0 - self.correction_quantile, axis=0)
        self.target_low_ = np.nanquantile(target_array, self.target_quantile, axis=0)
        self.target_high_ = np.nanquantile(target_array, 1.0 - self.target_quantile, axis=0)
        return self

    def predict(self, x: pd.DataFrame, baseline: pd.DataFrame | np.ndarray) -> np.ndarray:
        correction = np.asarray(self.estimator.predict(x), dtype=float)
        correction = np.clip(correction, self.correction_low_, self.correction_high_)
        prediction = np.asarray(baseline, dtype=float) + correction
        return np.clip(prediction, self.target_low_, self.target_high_)


def candidate_specs() -> list[CandidateSpec]:
    return [
        CandidateSpec("ridge", {"alpha": alpha})
        for alpha in [10.0, 30.0, 100.0, 300.0, 1000.0]
    ] + [
        CandidateSpec("pls", {"n_components": components})
        for components in [2, 4, 8]
    ] + [
        CandidateSpec("elastic_net", {"alpha": alpha, "l1_ratio": l1_ratio})
        for alpha, l1_ratio in [(0.001, 0.2), (0.01, 0.2), (0.01, 0.5), (0.05, 0.2)]
    ] + [
        CandidateSpec(
            "hist_boosting",
            {
                "learning_rate": learning_rate,
                "max_leaf_nodes": leaves,
                "min_samples_leaf": min_leaf,
                "l2_regularization": l2,
            },
        )
        for learning_rate, leaves, min_leaf, l2 in [
            (0.03, 7, 30, 5.0),
            (0.05, 7, 40, 10.0),
            (0.03, 15, 30, 10.0),
        ]
    ] + [
        CandidateSpec("mlp", {"hidden_layer_sizes": [16], "alpha": 0.01}),
        CandidateSpec("mlp", {"hidden_layer_sizes": [32, 16], "alpha": 0.1}),
    ]


def grouped_candidate_specs() -> dict[str, list[CandidateSpec]]:
    result: dict[str, list[CandidateSpec]] = {}
    for spec in candidate_specs():
        result.setdefault(spec.family, []).append(spec)
    return result


def build_estimator(spec: CandidateSpec, n_features: int, n_samples: int) -> TargetScaledRegressor:
    if spec.family == "ridge":
        model: BaseEstimator = Pipeline(
            [
                ("imputer", SimpleImputer(strategy="median", add_indicator=True)),
                ("scale", StandardScaler()),
                ("model", Ridge(alpha=float(spec.params["alpha"]))),
            ]
        )
    elif spec.family == "pls":
        components = min(int(spec.params["n_components"]), n_features, max(1, n_samples - 1))
        model = Pipeline(
            [
                ("imputer", SimpleImputer(strategy="median", add_indicator=True)),
                ("scale", StandardScaler()),
                ("model", PLSRegression(n_components=components, scale=False, max_iter=1000)),
            ]
        )
    elif spec.family == "elastic_net":
        model = Pipeline(
            [
                ("imputer", SimpleImputer(strategy="median", add_indicator=True)),
                ("scale", StandardScaler()),
                (
                    "model",
                    MultiTaskElasticNet(
                        alpha=float(spec.params["alpha"]),
                        l1_ratio=float(spec.params["l1_ratio"]),
                        max_iter=10000,
                        random_state=42,
                    ),
                ),
            ]
        )
    elif spec.family == "hist_boosting":
        base = HistGradientBoostingRegressor(
            learning_rate=float(spec.params["learning_rate"]),
            max_iter=250,
            max_leaf_nodes=int(spec.params["max_leaf_nodes"]),
            min_samples_leaf=int(spec.params["min_samples_leaf"]),
            l2_regularization=float(spec.params["l2_regularization"]),
            early_stopping=False,
            random_state=42,
        )
        model = Pipeline(
            [
                ("imputer", SimpleImputer(strategy="median", add_indicator=True)),
                ("model", MultiOutputRegressor(base, n_jobs=-1)),
            ]
        )
    elif spec.family == "mlp":
        model = Pipeline(
            [
                ("imputer", SimpleImputer(strategy="median", add_indicator=True)),
                ("scale", RobustScaler()),
                (
                    "model",
                    MLPRegressor(
                        hidden_layer_sizes=tuple(int(value) for value in spec.params["hidden_layer_sizes"]),
                        activation="relu",
                        solver="adam",
                        alpha=float(spec.params["alpha"]),
                        learning_rate_init=0.001,
                        max_iter=1200,
                        early_stopping=False,
                        random_state=42,
                    ),
                ),
            ]
        )
    else:
        raise ValueError(f"Unknown model family: {spec.family}")

    return TargetScaledRegressor(model)
