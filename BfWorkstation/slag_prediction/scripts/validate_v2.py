from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

import numpy as np
import pandas as pd

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset
from slag_prediction.production import SlagPredictionBundle


def main() -> None:
    parser = argparse.ArgumentParser(description="Independently validate the accepted v2 artifact and reports.")
    parser.add_argument("--model", required=True)
    parser.add_argument("--data", required=True)
    parser.add_argument("--predictions", required=True)
    parser.add_argument("--report-dir", required=True)
    parser.add_argument("--config", default=None)
    args = parser.parse_args()

    config = load_config(args.config)
    root = Path(args.report_dir)
    bundle = SlagPredictionBundle.load(args.model)
    if bundle.version != "slag-residual-ridge-v2":
        raise ValueError(f"Unexpected model version: {bundle.version}")
    if bundle.feature_set != "v1_plus_central":
        raise ValueError(f"Unexpected feature set: {bundle.feature_set}")

    metadata = json.loads(Path(args.model).with_suffix(".metadata.json").read_text(encoding="utf-8"))
    if metadata["accepted_candidate"] != "v1_plus_central" or metadata["folds_won"] != "5/5":
        raise ValueError("Metadata does not describe the accepted candidate")

    candidates = pd.read_csv(root / "tables" / "stage8_all_candidates.csv")
    accepted = candidates[candidates["candidate"] == "v1_plus_central"].iloc[0]
    if not (
        accepted["weighted_mae"] < accepted["reference_weighted_mae"]
        and accepted["rmse_delta"] <= 0
        and accepted["folds_won_mae"] >= 4
        and accepted["last_fold_mae_delta"] < 0
    ):
        raise ValueError("Accepted candidate no longer passes the metric gate")

    bootstrap = pd.read_csv(root / "tables" / "stage8_component_bootstrap.csv")
    mean_bootstrap = bootstrap[
        (bootstrap["candidate"] == "v1_plus_central") & (bootstrap["target"] == "mean")
    ].iloc[0]
    if mean_bootstrap["ci95_low"] <= 0:
        raise ValueError("Accepted candidate is not statistically confirmed")

    interval_metrics = pd.read_csv(root / "tables" / "stage7_interval_metrics.csv")
    overall = interval_metrics[interval_metrics["regime"] == "all"]
    if not (overall["coverage80"].between(0.75, 0.90).all() and overall["coverage90"].between(0.85, 0.97).all()):
        raise ValueError("Temporal conformal coverage is outside the validation tolerance")

    source = read_dataset(args.data)
    recalculated = bundle.predict(source).reset_index(drop=True)
    saved = pd.read_excel(args.predictions).reset_index(drop=True)
    if len(recalculated) != len(saved):
        raise ValueError("Saved predictions have a different row count")
    for target in config.targets:
        oxide = target.removeprefix("lab_").rsplit("_", 1)[0]
        if not np.allclose(recalculated[f"prediction_{oxide}"], saved[f"prediction_{oxide}"], atol=1e-10):
            raise ValueError(f"Saved prediction mismatch for {oxide}")
        if not (
            saved[f"lower90_{oxide}"].le(saved[f"lower80_{oxide}"]).all()
            and saved[f"lower80_{oxide}"].le(saved[f"prediction_{oxide}"]).all()
            and saved[f"prediction_{oxide}"].le(saved[f"upper80_{oxide}"]).all()
            and saved[f"upper80_{oxide}"].le(saved[f"upper90_{oxide}"]).all()
        ):
            raise ValueError(f"Invalid nested intervals for {oxide}")
    caution = saved["prediction_status"].eq("caution")
    if not saved.loc[caution, "caution_reasons"].fillna("").ne("").all():
        raise ValueError("A caution row is missing its reason")

    print(
        json.dumps(
            {
                "model_version": bundle.version,
                "rows": len(saved),
                "weighted_mae": float(accepted["weighted_mae"]),
                "bootstrap_ci95_low": float(mean_bootstrap["ci95_low"]),
                "normal_rows": int((~caution).sum()),
                "caution_rows": int(caution.sum()),
                "status": "validated",
            },
            ensure_ascii=False,
        )
    )


if __name__ == "__main__":
    main()
