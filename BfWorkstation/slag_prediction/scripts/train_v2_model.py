from __future__ import annotations

import argparse
import hashlib
import json
import sys
from pathlib import Path

import pandas as pd

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.advanced_models import CandidateSpec
from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset
from slag_prediction.production import fit_production_bundle


def main() -> None:
    parser = argparse.ArgumentParser(description="Train accepted slag Residual Ridge v2.")
    parser.add_argument("--data", required=True)
    parser.add_argument("--history-predictions", required=True)
    parser.add_argument("--calibration", required=True)
    parser.add_argument("--out", default=str(ROOT / "models" / "slag_residual_ridge_v2.joblib"))
    parser.add_argument("--config", default=None)
    args = parser.parse_args()

    config = load_config(args.config)
    data_path = Path(args.data)
    df = read_dataset(data_path)
    predictions = pd.read_csv(args.history_predictions)
    selected = predictions[predictions["feature_set"] == "v1_plus_central"]
    calibration = pd.read_csv(args.calibration).set_index("target")

    raw_q80 = {}
    raw_q90 = {}
    for target in config.targets:
        error = (selected[f"prediction_{target}"] - selected[f"actual_{target}"]).abs()
        raw_q80[target] = float(error.quantile(0.80))
        raw_q90[target] = float(error.quantile(0.90))

    bundle = fit_production_bundle(
        df,
        targets=config.targets,
        feature_set="v1_plus_central",
        spec=CandidateSpec("ridge", {"alpha": 1000.0}),
        error_q80=pd.Series(raw_q80),
        error_q90=pd.Series(raw_q90),
        normalized_error_q80=calibration["normalized_conformal_q80"],
        normalized_error_q90=calibration["normalized_conformal_q90"],
        delay_threshold_minutes=config.delay_threshold_minutes,
        shutdown_threshold_minutes=config.shutdown_threshold_minutes,
        version="slag-residual-ridge-v2",
        metadata={
            "source_file": data_path.name,
            "source_sha256": hashlib.sha256(data_path.read_bytes()).hexdigest(),
            "validation_method": "5-fold nested expanding walk-forward plus moving-block bootstrap",
            "accepted_candidate": "v1_plus_central",
            "weighted_mae": 0.5104058954229951,
            "v1_weighted_mae": 0.5171650397177947,
            "weighted_rmse": 0.6948,
            "folds_won": "5/5",
            "bootstrap_ci95_improvement": [0.0030292931198468145, 0.012098661412458505],
            "operating_mode": "shadow",
        },
    )
    model_path = Path(args.out)
    model_path.parent.mkdir(parents=True, exist_ok=True)
    bundle.save(str(model_path))
    metadata_path = model_path.with_suffix(".metadata.json")
    metadata_path.write_text(json.dumps(bundle.metadata, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"model: {model_path}")
    print(f"metadata: {metadata_path}")


if __name__ == "__main__":
    main()
