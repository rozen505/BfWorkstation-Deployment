from __future__ import annotations

import pandas as pd
from fastapi.testclient import TestClient

from slag_prediction.api import create_app
from slag_prediction.schema import OXIDES, TARGETS


class FakeBundle:
    version = "test-slag-v2"
    targets = TARGETS
    feature_columns = ["feature_1", "feature_2"]
    metadata = {
        "operating_mode": "shadow",
        "training_rows": 1198,
        "training_start": "2025-02-23 08:05:00",
        "training_end": "2025-09-20 13:55:00",
    }

    def predict(self, frame: pd.DataFrame) -> pd.DataFrame:
        result = pd.DataFrame(
            {
                "DateBeg": frame["DateBeg"],
                "model_version": self.version,
                "prediction_status": "normal",
                "caution_reasons": "",
                "missing_feature_share": 0.0,
                "out_of_range_feature_share": 0.0,
                "burden_change_score": 0.2,
                "uncertainty_factor": 1.0,
                "missing_model_columns": "",
            }
        )
        for position, oxide in enumerate(OXIDES):
            baseline = 40.0 + position
            prediction = baseline + 0.1
            result[f"baseline_{oxide}"] = baseline
            result[f"prediction_{oxide}"] = prediction
            result[f"correction_{oxide}"] = 0.1
            result[f"lower80_{oxide}"] = prediction - 0.5
            result[f"upper80_{oxide}"] = prediction + 0.5
            result[f"lower90_{oxide}"] = prediction - 0.8
            result[f"upper90_{oxide}"] = prediction + 0.8
            result[f"error90_{oxide}"] = 0.8
        return result


def valid_record() -> dict[str, object]:
    record: dict[str, object] = {
        "DateBeg": "2026-07-20T10:00:00Z",
        "interval_1": 120.0,
        "interval_2": 125.0,
        "interval_3": 130.0,
        "exist_1": 1,
        "exist_2": 1,
        "exist_3": 1,
    }
    for lag in range(2, 5):
        for position, oxide in enumerate(OXIDES):
            record[f"lab_{oxide}_{lag}"] = 8.0 + position + lag
    for lag in range(1, 8):
        for position, oxide in enumerate(OXIDES):
            record[f"{oxide}_{lag}"] = 100.0 + 10 * position + lag
    return record


def test_health_model_info_and_prediction() -> None:
    app = create_app(bundle=FakeBundle())
    with TestClient(app) as client:
        health = client.get("/health")
        assert health.status_code == 200
        assert health.json() == {"status": "ok", "model_version": "test-slag-v2"}

        model = client.get("/api/v1/slag/model")
        assert model.status_code == 200
        assert model.json()["feature_count"] == 2
        assert "lab_CaO_2" in model.json()["raw_input_fields"]

        response = client.post(
            "/api/v1/slag/predict",
            json={"records": [valid_record()]},
        )
        assert response.status_code == 200
        payload = response.json()["records"][0]
        assert payload["prediction_status"] == "normal"
        assert set(payload["components"]) == set(OXIDES)
        assert payload["components"]["CaO"]["prediction"] == 40.1


def test_ui_and_real_demo_samples_are_served() -> None:
    app = create_app(bundle=FakeBundle())
    with TestClient(app) as client:
        page = client.get("/")
        assert page.status_code == 200
        assert "Прогноз состава шлака" in page.text
        assert 'data-theme="dark"' in page.text
        assert "RMSE" in page.text
        assert "Основность CaO/SiO₂" in page.text

        response = client.get("/api/v1/slag/demo-samples")
        assert response.status_code == 200
        samples = response.json()["samples"]
        assert len(samples) >= 1
        assert set(samples[0]["actual"]) == set(OXIDES)
        assert not any(target in samples[0]["record"] for target in TARGETS)
        assert all(
            sample["record"][f"exist_{index}"] == 1
            for sample in samples
            for index in range(1, 4)
        )

        prediction = client.post(
            "/api/v1/slag/predict",
            json={"records": [samples[0]["record"]]},
        )
        assert prediction.status_code == 200


def test_request_rejects_target_leakage_and_inconsistent_history() -> None:
    app = create_app(bundle=FakeBundle())
    with TestClient(app) as client:
        leaked = valid_record()
        leaked["lab_CaO_1"] = 40.0
        response = client.post("/api/v1/slag/predict", json={"records": [leaked]})
        assert response.status_code == 422

        inconsistent = valid_record()
        inconsistent["exist_1"] = 0
        response = client.post(
            "/api/v1/slag/predict",
            json={"records": [inconsistent]},
        )
        assert response.status_code == 422


def test_saved_production_model_is_served_by_api() -> None:
    with TestClient(create_app()) as client:
        response = client.post(
            "/api/v1/slag/predict",
            json={"records": [valid_record()]},
        )

    assert response.status_code == 200
    payload = response.json()["records"][0]
    assert payload["model_version"] == "slag-residual-ridge-v3-expanded"
    assert set(payload["components"]) == set(OXIDES)
