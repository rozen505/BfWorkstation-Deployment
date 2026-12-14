from __future__ import annotations

import argparse
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset
from slag_prediction.history_experiments import render_history_summary, run_history_ablation
from slag_prediction.history_features import history_availability


def main() -> None:
    parser = argparse.ArgumentParser(description="Evaluate interpretable slag-history features.")
    parser.add_argument("--data", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--config", default=None)
    args = parser.parse_args()

    output = Path(args.out)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)
    df = read_dataset(args.data)
    metrics, comparison, selections, predictions = run_history_ablation(df, load_config(args.config))
    availability = history_availability(df)
    metrics.to_csv(tables / "stage2_history_metrics.csv", index=False, encoding="utf-8-sig")
    comparison.to_csv(tables / "stage2_history_comparison.csv", index=False, encoding="utf-8-sig")
    selections.to_csv(tables / "stage2_history_selections.csv", index=False, encoding="utf-8-sig")
    predictions.to_csv(tables / "stage2_history_predictions.csv", index=False, encoding="utf-8-sig")
    availability.to_csv(tables / "stage2_history_availability.csv", index=False, encoding="utf-8-sig")
    (output / "stage2_history_summary.md").write_text(
        render_history_summary(comparison, selections, availability), encoding="utf-8"
    )
    print(f"Stage 2 history report: {output / 'stage2_history_summary.md'}")


if __name__ == "__main__":
    main()
