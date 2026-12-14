from __future__ import annotations

import json
import os
from contextlib import asynccontextmanager
from datetime import datetime
from pathlib import Path
from typing import Any

import numpy as np
import pandas as pd
from fastapi import FastAPI, HTTPException
from fastapi.concurrency import run_in_threadpool
from fastapi.responses import FileResponse
from fastapi.staticfiles import StaticFiles
from pydantic import BaseModel, ConfigDict, Field, model_validator

from .production import SlagPredictionBundle
from .model_registry import ModelRegistry
from .schema import OXIDES


DEFAULT_MODEL_PATH = Path(__file__).resolve().parents[2] / "models" / "slag_residual_ridge_v3.joblib"
UI_DIRECTORY = Path(__file__).resolve().parent / "web"
DEMO_SAMPLES_PATH = UI_DIRECTORY / "demo-samples.json"


class SlagPredictionInput(BaseModel):
    """Raw values available before the current slag analysis is known."""

    model_config = ConfigDict(extra="forbid")

    DateBeg: datetime = Field(description="Current release start timestamp.")

    interval_1: float | None = Field(description="Minutes between current and previous release.")
    interval_2: float | None = Field(description="Minutes between previous releases 1 and 2.")
    interval_3: float | None = Field(description="Minutes between previous releases 2 and 3.")

    exist_1: int = Field(ge=0, le=1, description="Previous slag analysis is available (lag 2).")
    exist_2: int = Field(ge=0, le=1, description="Second previous slag analysis is available (lag 3).")
    exist_3: int = Field(ge=0, le=1, description="Third previous slag analysis is available (lag 4).")

    lab_CaO_2: float | None
    lab_SiO2_2: float | None
    lab_Al2O3_2: float | None
    lab_MgO_2: float | None
    lab_CaO_3: float | None
    lab_SiO2_3: float | None
    lab_Al2O3_3: float | None
    lab_MgO_3: float | None
    lab_CaO_4: float | None
    lab_SiO2_4: float | None
    lab_Al2O3_4: float | None
    lab_MgO_4: float | None

    CaO_1: float | None
    SiO2_1: float | None
    Al2O3_1: float | None
    MgO_1: float | None
    CaO_2: float | None
    SiO2_2: float | None
    Al2O3_2: float | None
    MgO_2: float | None
    CaO_3: float | None
    SiO2_3: float | None
    Al2O3_3: float | None
    MgO_3: float | None
    CaO_4: float | None
    SiO2_4: float | None
    Al2O3_4: float | None
    MgO_4: float | None
    CaO_5: float | None
    SiO2_5: float | None
    Al2O3_5: float | None
    MgO_5: float | None
    CaO_6: float | None
    SiO2_6: float | None
    Al2O3_6: float | None
    MgO_6: float | None
    CaO_7: float | None
    SiO2_7: float | None
    Al2O3_7: float | None
    MgO_7: float | None

    @model_validator(mode="after")
    def validate_history_availability(self) -> "SlagPredictionInput":
        for flag_index, lag in ((1, 2), (2, 3), (3, 4)):
            flag = getattr(self, f"exist_{flag_index}")
            values = [getattr(self, f"lab_{oxide}_{lag}") for oxide in OXIDES]
            if flag == 1 and any(value is None for value in values):
                raise ValueError(
                    f"exist_{flag_index}=1 requires all lab_*_{lag} values"
                )
            if flag == 0 and any(value is not None for value in values):
                raise ValueError(
                    f"exist_{flag_index}=0 requires all lab_*_{lag} values to be null"
                )
        return self


class SlagPredictionRequest(BaseModel):
    model_config = ConfigDict(extra="forbid")

    records: list[SlagPredictionInput] = Field(min_length=1, max_length=1000)
    model_version: str | None = None


class ComponentPrediction(BaseModel):
    baseline: float
    prediction: float
    correction: float
    lower80: float
    upper80: float
    lower90: float
    upper90: float
    error90: float


class PredictionDiagnostics(BaseModel):
    missing_feature_share: float
    out_of_range_feature_share: float
    burden_change_score: float | None
    uncertainty_factor: float
    missing_model_columns: list[str]


class SlagPredictionResult(BaseModel):
    date_beg: datetime
    model_version: str
    prediction_status: str
    caution_reasons: list[str]
    diagnostics: PredictionDiagnostics
    components: dict[str, ComponentPrediction]


class SlagPredictionResponse(BaseModel):
    records: list[SlagPredictionResult]


class HealthResponse(BaseModel):
    status: str
    model_version: str


class ModelInfoResponse(BaseModel):
    version: str
    operating_mode: str
    targets: list[str]
    raw_input_fields: list[str]
    feature_count: int
    feature_set: str
    furnace_id: int
    input_schema: str
    training_rows: int | None
    training_start: str | None
    training_end: str | None


class ActualComposition(BaseModel):
    model_config = ConfigDict(extra="forbid", allow_inf_nan=False)
    CaO: float = Field(gt=0, lt=100)
    SiO2: float = Field(gt=0, lt=100)
    Al2O3: float = Field(gt=0, lt=100)
    MgO: float = Field(gt=0, lt=100)


class TrainingRecord(BaseModel):
    model_config = ConfigDict(extra="forbid")
    input: SlagPredictionInput
    actual: ActualComposition


class ModelTrainRequest(BaseModel):
    model_config = ConfigDict(extra="forbid")
    version: str = Field(pattern=r"^[a-zA-Z0-9][a-zA-Z0-9_-]{0,100}$")
    furnace_id: int = Field(ge=1, le=100)
    feature_set: str = "v1_plus_central"
    records: list[TrainingRecord] = Field(min_length=50, max_length=10000)
    error_q80: dict[str, float] | None = None
    error_q90: dict[str, float] | None = None
    metadata: dict[str, str] | None = None

    @model_validator(mode="after")
    def validate_settings(self):
        if self.feature_set != "v1_plus_central":
            raise ValueError("This endpoint uses the approved v1_plus_central feature set")
        for values in (self.error_q80, self.error_q90):
            if values is not None and (set(values) != set(OXIDES) or any(not np.isfinite(v) or v < 0 for v in values.values())):
                raise ValueError("Error quantiles must contain four finite, nonnegative values")
        return self


class DemoSample(BaseModel):
    id: str
    label: str
    record: SlagPredictionInput
    actual: ActualComposition


class DemoSamplesResponse(BaseModel):
    samples: list[DemoSample]


def create_app(
    bundle: SlagPredictionBundle | Any | None = None,
    model_path: str | Path | None = None,
    registry_path: str | Path | None = None,
) -> FastAPI:
    resolved_model_path = Path(
        model_path or os.environ.get("SLAG_MODEL_PATH", DEFAULT_MODEL_PATH)
    )

    @asynccontextmanager
    async def lifespan(app: FastAPI):
        app.state.bundle = bundle or SlagPredictionBundle.load(str(resolved_model_path))
        app.state.registry = ModelRegistry(app.state.bundle, Path(registry_path or os.environ.get(
            "SLAG_MODEL_REGISTRY", resolved_model_path.parent / "registry")))
        yield

    app = FastAPI(
        title="Slag Predictions API",
        version="1.0.0",
        description=(
            "Prediction of CaO, SiO2, Al2O3 and MgO before the current "
            "laboratory slag analysis is available."
        ),
        lifespan=lifespan,
    )
    app.mount(
        "/ui/assets",
        StaticFiles(directory=UI_DIRECTORY),
        name="slag-prediction-ui-assets",
    )

    @app.get("/", include_in_schema=False)
    @app.get("/ui", include_in_schema=False)
    async def prediction_ui() -> FileResponse:
        return FileResponse(UI_DIRECTORY / "index.html")

    @app.get("/health", response_model=HealthResponse, tags=["service"])
    async def health() -> HealthResponse:
        model = app.state.bundle
        return HealthResponse(status="ok", model_version=model.version)

    @app.get("/api/v1/slag/model", response_model=ModelInfoResponse, tags=["slag"])
    async def model_info() -> ModelInfoResponse:
        return describe_model(app.state.bundle)

    def describe_model(model) -> ModelInfoResponse:
        metadata = getattr(model, "metadata", {}) or {}
        return ModelInfoResponse(
            version=model.version,
            operating_mode=str(metadata.get("operating_mode", "shadow")),
            targets=list(model.targets),
            raw_input_fields=list(SlagPredictionInput.model_fields),
            feature_count=len(model.feature_columns),
            feature_set=str(getattr(model, "feature_set", metadata.get("feature_set", "v1_plus_central"))),
            furnace_id=int(metadata.get("furnace_id", metadata.get("furnace_number", 1))),
            input_schema=str(metadata.get("input_schema", "legacy_export_material_rows_v1"
                if model.version == "slag-residual-ridge-v3-expanded" else "turnover_totals_v1")),
            training_rows=_optional_int(metadata.get("training_rows")),
            training_start=_optional_str(metadata.get("training_start")),
            training_end=_optional_str(metadata.get("training_end")),
        )

    @app.get("/api/v1/slag/models/{version}", response_model=ModelInfoResponse, tags=["models"])
    async def registered_model_info(version: str):
        try:
            model = await run_in_threadpool(app.state.registry.get, version)
            return describe_model(model)
        except FileNotFoundError as exc:
            raise HTTPException(404, str(exc)) from exc
        except ValueError as exc:
            raise HTTPException(422, str(exc)) from exc

    @app.post("/api/v1/slag/models/train", response_model=ModelInfoResponse, tags=["models"])
    async def train_model(request: ModelTrainRequest):
        try:
            model = await run_in_threadpool(app.state.registry.train, request)
            return describe_model(model)
        except (FileExistsError, BlockingIOError) as exc:
            raise HTTPException(409, str(exc)) from exc
        except (KeyError, TypeError, ValueError) as exc:
            raise HTTPException(422, str(exc)) from exc

    @app.get(
        "/api/v1/slag/demo-samples",
        response_model=DemoSamplesResponse,
        tags=["slag"],
    )
    async def demo_samples() -> DemoSamplesResponse:
        payload = json.loads(DEMO_SAMPLES_PATH.read_text(encoding="utf-8"))
        return DemoSamplesResponse.model_validate(payload)

    @app.post(
        "/api/v1/slag/predict",
        response_model=SlagPredictionResponse,
        tags=["slag"],
    )
    async def predict(request: SlagPredictionRequest) -> SlagPredictionResponse:
        frame = pd.DataFrame(
            [record.model_dump(mode="python") for record in request.records]
        )
        try:
            model = await run_in_threadpool(app.state.registry.get, request.model_version)
            prediction = await run_in_threadpool(model.predict, frame)
            return _to_response(prediction)
        except FileNotFoundError as exc:
            raise HTTPException(status_code=404, detail=str(exc)) from exc
        except (KeyError, TypeError, ValueError) as exc:
            raise HTTPException(status_code=422, detail=str(exc)) from exc

    return app


def _to_response(prediction: pd.DataFrame) -> SlagPredictionResponse:
    records: list[SlagPredictionResult] = []
    for _, row in prediction.iterrows():
        components = {
            oxide: ComponentPrediction(
                baseline=_required_float(row[f"baseline_{oxide}"]),
                prediction=_required_float(row[f"prediction_{oxide}"]),
                correction=_required_float(row[f"correction_{oxide}"]),
                lower80=_required_float(row[f"lower80_{oxide}"]),
                upper80=_required_float(row[f"upper80_{oxide}"]),
                lower90=_required_float(row[f"lower90_{oxide}"]),
                upper90=_required_float(row[f"upper90_{oxide}"]),
                error90=_required_float(row[f"error90_{oxide}"]),
            )
            for oxide in OXIDES
        }
        records.append(
            SlagPredictionResult(
                date_beg=pd.Timestamp(row["DateBeg"]).to_pydatetime(),
                model_version=str(row["model_version"]),
                prediction_status=str(row["prediction_status"]),
                caution_reasons=_split_csv(row.get("caution_reasons")),
                diagnostics=PredictionDiagnostics(
                    missing_feature_share=_required_float(row["missing_feature_share"]),
                    out_of_range_feature_share=_required_float(
                        row["out_of_range_feature_share"]
                    ),
                    burden_change_score=_optional_float(row.get("burden_change_score")),
                    uncertainty_factor=_required_float(row["uncertainty_factor"]),
                    missing_model_columns=_split_csv(row.get("missing_model_columns")),
                ),
                components=components,
            )
        )
    return SlagPredictionResponse(records=records)


def _split_csv(value: Any) -> list[str]:
    if value is None or pd.isna(value):
        return []
    return [part for part in str(value).split(",") if part]


def _required_float(value: Any) -> float:
    result = float(value)
    if not np.isfinite(result):
        raise ValueError("Prediction contains a non-finite numeric value")
    return result


def _optional_float(value: Any) -> float | None:
    if value is None or pd.isna(value):
        return None
    result = float(value)
    return result if np.isfinite(result) else None


def _optional_int(value: Any) -> int | None:
    if value is None:
        return None
    return int(value)


def _optional_str(value: Any) -> str | None:
    if value is None:
        return None
    return str(value)


app = create_app()
