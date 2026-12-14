from __future__ import annotations

import argparse
import hashlib
import json
import sys
from pathlib import Path

import pandas as pd


ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.advanced_models import CandidateSpec  # noqa: E402
from slag_prediction.config import load_config  # noqa: E402
from slag_prediction.data_loader import read_dataset  # noqa: E402
from slag_prediction.production import fit_production_bundle  # noqa: E402


def main() -> None:
    parser = argparse.ArgumentParser(
        description="Train the expanded first-furnace Ridge production artifact."
    )
    parser.add_argument("--data", required=True)
    parser.add_argument("--cleaned-rows", required=True)
    parser.add_argument("--predictions", required=True)
    parser.add_argument("--metrics", required=True)
    parser.add_argument("--config", default=None)
    parser.add_argument(
        "--out",
        default=str(ROOT / "models" / "slag_residual_ridge_v3.joblib"),
    )
    args = parser.parse_args()

    config = load_config(args.config)
    data_path = Path(args.data).resolve()
    source = read_dataset(data_path)
    source["source_excel_row"] = source.index + 2

    cleaned_rows_path = Path(args.cleaned_rows).resolve()
    cleaned_rows = pd.read_csv(cleaned_rows_path)
    selected_rows = set(
        pd.to_numeric(cleaned_rows["source_excel_row"], errors="raise").astype(int)
    )
    training = source.loc[source["source_excel_row"].isin(selected_rows)].copy()
    training = training.sort_values(config.time_column).reset_index(drop=True)
    if len(training) != len(selected_rows):
        raise ValueError(
            f"Cleaned row mapping is incomplete: expected {len(selected_rows)}, got {len(training)}"
        )

    predictions_path = Path(args.predictions).resolve()
    predictions = pd.read_csv(predictions_path)
    error_q80: dict[str, float] = {}
    error_q90: dict[str, float] = {}
    for target in config.targets:
        error = (
            pd.to_numeric(predictions[f"ridge_{target}"], errors="raise")
            - pd.to_numeric(predictions[f"actual_{target}"], errors="raise")
        ).abs()
        error_q80[target] = float(error.quantile(0.80))
        error_q90[target] = float(error.quantile(0.90))

    metrics_path = Path(args.metrics).resolve()
    metrics = pd.read_csv(metrics_path)
    ridge = _metric_row(metrics, "ridge_v2_cleaned")
    baseline = _metric_row(metrics, "last_available_slag")

    metadata = {
        "source_file": data_path.name,
        "source_sha256": _sha256(data_path),
        "cleaned_rows_file": cleaned_rows_path.name,
        "cleaned_rows_sha256": _sha256(cleaned_rows_path),
        "validation_predictions_file": predictions_path.name,
        "validation_predictions_sha256": _sha256(predictions_path),
        "validation_method": "5-fold nested expanding walk-forward on cleaned data",
        "cleaning_threshold_scope": "full_sample_retrospective",
        "accepted_candidate": "ridge_v2_cleaned",
        "validation_rows": int(ridge["n"]),
        "weighted_mae": float(ridge["mae"]),
        "weighted_rmse": float(ridge["rmse"]),
        "baseline_mae": float(baseline["mae"]),
        "mae_improvement_vs_baseline": float(baseline["mae"] - ridge["mae"]),
        "operating_mode": "shadow",
        "furnace_scope": "first_furnace",
    }
    bundle = fit_production_bundle(
        training,
        targets=config.targets,
        feature_set="v1_plus_central",
        spec=CandidateSpec("ridge", {"alpha": 1000.0}),
        error_q80=pd.Series(error_q80),
        error_q90=pd.Series(error_q90),
        delay_threshold_minutes=config.delay_threshold_minutes,
        shutdown_threshold_minutes=config.shutdown_threshold_minutes,
        metadata=metadata,
        version="slag-residual-ridge-v3-expanded",
    )

    model_path = Path(args.out).resolve()
    model_path.parent.mkdir(parents=True, exist_ok=True)
    bundle.save(str(model_path))
    metadata_path = model_path.with_suffix(".metadata.json")
    metadata_path.write_text(
        json.dumps(bundle.metadata, ensure_ascii=False, indent=2),
        encoding="utf-8",
    )
    print(
        json.dumps(
            {
                "model": str(model_path),
                "metadata": str(metadata_path),
                "training_rows": len(training),
                "validation_rows": int(ridge["n"]),
                "validation_mae": float(ridge["mae"]),
                "validation_rmse": float(ridge["rmse"]),
                "baseline_mae": float(baseline["mae"]),
            },
            ensure_ascii=False,
            indent=2,
        )
    )


def _metric_row(metrics: pd.DataFrame, model: str) -> pd.Series:
    selected = metrics.loc[
        metrics["model"].eq(model) & metrics["target"].eq("mean")
    ]
    if len(selected) != 1:
        raise ValueError(f"Expected one mean metric row for {model}, got {len(selected)}")
    return selected.iloc[0]


def _sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


if __name__ == "__main__":
    main()
