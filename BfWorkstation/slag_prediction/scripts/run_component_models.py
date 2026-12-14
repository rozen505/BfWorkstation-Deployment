from __future__ import annotations

import argparse
import sys
from pathlib import Path

import pandas as pd

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.component_experiments import render_component_summary, run_component_experiment
from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset


def main() -> None:
    parser = argparse.ArgumentParser(description="Evaluate separate residual models for each slag component.")
    parser.add_argument("--data", required=True)
    parser.add_argument("--reference-predictions", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--config", default=None)
    args = parser.parse_args()

    output = Path(args.out)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)
    results = run_component_experiment(
        read_dataset(args.data),
        pd.read_csv(args.reference_predictions),
        load_config(args.config),
    )
    metrics, comparison, selections, predictions = results
    metrics.to_csv(tables / "stage3_component_metrics.csv", index=False, encoding="utf-8-sig")
    comparison.to_csv(tables / "stage3_component_comparison.csv", index=False, encoding="utf-8-sig")
    selections.to_csv(tables / "stage3_component_selections.csv", index=False, encoding="utf-8-sig")
    predictions.to_csv(tables / "stage3_component_predictions.csv", index=False, encoding="utf-8-sig")
    (output / "stage3_component_summary.md").write_text(
        render_component_summary(comparison, selections), encoding="utf-8"
    )
    print(f"Stage 3 component report: {output / 'stage3_component_summary.md'}")


if __name__ == "__main__":
    main()
