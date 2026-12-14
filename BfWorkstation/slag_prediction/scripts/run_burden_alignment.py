from __future__ import annotations

import argparse
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.burden_alignment import render_alignment_summary, run_burden_alignment_experiment
from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset


def main() -> None:
    parser = argparse.ArgumentParser(description="Evaluate burden-to-release temporal alignment.")
    parser.add_argument("--data", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--config", default=None)
    args = parser.parse_args()

    output = Path(args.out)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)
    config = load_config(args.config)
    results = run_burden_alignment_experiment(read_dataset(args.data), config)
    metrics, comparison, selections, predictions = results
    metrics.to_csv(tables / "stage1_alignment_metrics.csv", index=False, encoding="utf-8-sig")
    comparison.to_csv(tables / "stage1_alignment_comparison.csv", index=False, encoding="utf-8-sig")
    selections.to_csv(tables / "stage1_alignment_selections.csv", index=False, encoding="utf-8-sig")
    predictions.to_csv(tables / "stage1_alignment_predictions.csv", index=False, encoding="utf-8-sig")
    (output / "stage1_alignment_summary.md").write_text(
        render_alignment_summary(comparison, selections), encoding="utf-8"
    )
    print(f"Stage 1 alignment report: {output / 'stage1_alignment_summary.md'}")


if __name__ == "__main__":
    main()
