"""Immutable model artifacts. Dataset assembly, acceptance and activation belong to C#."""
from __future__ import annotations

import os
import re
from pathlib import Path
from threading import Lock
from collections import OrderedDict

import pandas as pd

from .advanced_models import CandidateSpec
from .production import SlagPredictionBundle, fit_production_bundle
from .schema import OXIDES, TARGETS


class ModelRegistry:
    def __init__(self, default, directory: Path):
        self.default = default
        self.directory = directory
        self.directory.mkdir(parents=True, exist_ok=True)
        self._training = Lock()
        self._cache_lock = Lock()
        self._cache = OrderedDict()

    def _path(self, version: str) -> Path:
        if not re.fullmatch(r"[a-zA-Z0-9][a-zA-Z0-9_-]{0,100}", version):
            raise ValueError("Invalid model version")
        return self.directory / (version + ".joblib")

    def get(self, version: str | None):
        if version is None or version == self.default.version:
            return self.default
        path = self._path(version)
        with self._cache_lock:
            model = self._cache.get(version)
            if model is not None:
                self._cache.move_to_end(version)
                return model
        if not path.is_file():
            raise FileNotFoundError("Model version was not found")
        model = SlagPredictionBundle.load(str(path))
        self._remember(model)
        return model

    def _remember(self, model):
        with self._cache_lock:
            self._cache[model.version] = model
            self._cache.move_to_end(model.version)
            while len(self._cache) > 4:
                self._cache.popitem(last=False)

    def train(self, request):
        path = self._path(request.version)
        if request.version == self.default.version or path.exists():
            raise FileExistsError("Model versions are immutable; choose a new version")
        if not self._training.acquire(blocking=False):
            raise BlockingIOError("Model training is already running")
        temporary = path.with_suffix(".tmp")
        try:
            # Checking again under the training lease prevents duplicate concurrent publication.
            if path.exists():
                raise FileExistsError("Model version already exists")
            records = []
            for item in request.records:
                record = item.input.model_dump(mode="python")
                record.update({"lab_" + oxide + "_1": getattr(item.actual, oxide) for oxide in OXIDES})
                records.append(record)
            frame = pd.DataFrame(records).sort_values("DateBeg").reset_index(drop=True)
            if frame.DateBeg.duplicated().any():
                raise ValueError("Duplicate release timestamps in training snapshot")
            # Only estimator-internal transforms are fitted here. No DB access or activation.
            quantiles = lambda values: pd.Series({"lab_" + oxide + "_1": (values or {}).get(oxide, 1.0) for oxide in OXIDES})
            model = fit_production_bundle(
                frame, TARGETS, request.feature_set, CandidateSpec("ridge", {"alpha": 1000.0}),
                quantiles(request.error_q80), quantiles(request.error_q90),
                metadata={**(request.metadata or {}), "furnace_id": request.furnace_id, "operating_mode": "shadow",
                          "input_schema": "turnover_totals_v1"},
                version=request.version,
            )
            model.save(str(temporary))
            os.rename(temporary, path)
            self._remember(model)
            return model
        finally:
            temporary.unlink(missing_ok=True)
            self._training.release()
