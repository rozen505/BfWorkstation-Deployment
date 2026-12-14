from datetime import datetime, timedelta

from fastapi.testclient import TestClient
from slag_prediction.api import create_app
from tests.test_api import FakeBundle, valid_record


def training_payload(version="candidate-f1-test"):
    records = []
    for i in range(60):
        record = valid_record()
        record["DateBeg"] = (datetime(2026, 7, 1) + timedelta(hours=i)).isoformat()
        record["CaO_1"] += i
        records.append({"input": record, "actual": {"CaO": 40 + i * .001, "SiO2": 36, "Al2O3": 12, "MgO": 8}})
    return {"version": version, "furnace_id": 1, "feature_set": "v1_plus_central", "records": records}


def test_train_version_predict_restart_and_immutability(tmp_path):
    payload = training_payload()
    app = create_app(bundle=FakeBundle(), registry_path=tmp_path)
    with TestClient(app) as client:
        response = client.post("/api/v1/slag/models/train", json=payload)
        assert response.status_code == 200, response.text
        assert response.json()["training_rows"] == 60
        assert response.json()["furnace_id"] == 1
        assert client.post("/api/v1/slag/models/train", json=payload).status_code == 409
        prediction = client.post("/api/v1/slag/predict", json={
            "records": [payload["records"][-1]["input"]], "model_version": payload["version"]})
        assert prediction.status_code == 200, prediction.text
        assert prediction.json()["records"][0]["model_version"] == payload["version"]
        # Training cannot silently replace the default serving model.
        assert client.get("/health").json()["model_version"] == FakeBundle.version
    with TestClient(create_app(bundle=FakeBundle(), registry_path=tmp_path)) as client:
        assert client.get("/api/v1/slag/models/" + payload["version"]).status_code == 200


def test_unknown_version_invalid_targets_duplicate_dates_and_forbidden_input(tmp_path):
    with TestClient(create_app(bundle=FakeBundle(), registry_path=tmp_path)) as client:
        assert client.post("/api/v1/slag/predict", json={"records": [valid_record()], "model_version": "absent"}).status_code == 404
        payload = training_payload()
        payload["records"][0]["input"]["lab_CaO_1"] = 40
        assert client.post("/api/v1/slag/models/train", json=payload).status_code == 422
        payload = training_payload()
        payload["records"][0]["actual"]["CaO"] = 0
        assert client.post("/api/v1/slag/models/train", json=payload).status_code == 422
        payload = training_payload()
        payload["records"][1]["input"]["DateBeg"] = payload["records"][0]["input"]["DateBeg"]
        assert client.post("/api/v1/slag/models/train", json=payload).status_code == 422
        assert not list(tmp_path.glob("*.joblib"))
