from __future__ import annotations

import argparse
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset
from slag_prediction.rolling_experiments import render_rolling_summary, run_rolling_experiment


def main() -> None:
    parser = argparse.ArgumentParser(description="Compare expanding and rolling training windows.")
    parser.add_argument("--data", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--config", default=None)
    args = parser.parse_args()

    output = Path(args.out)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)
    results = run_rolling_experiment(read_dataset(args.data), load_config(args.config))
    metrics, comparison, selections, predictions, coefficients, stability = results
    metrics.to_csv(tables / "stage5_window_metrics.csv", index=False, encoding="utf-8-sig")
    comparison.to_csv(tables / "stage5_window_comparison.csv", index=False, encoding="utf-8-sig")
    selections.to_csv(tables / "stage5_window_selections.csv", index=False, encoding="utf-8-sig")
    predictions.to_csv(tables / "stage5_window_predictions.csv", index=False, encoding="utf-8-sig")
    coefficients.to_csv(tables / "stage5_coefficients.csv", index=False, encoding="utf-8-sig")
    stability.to_csv(tables / "stage5_coefficient_stability.csv", index=False, encoding="utf-8-sig")
    (output / "stage5_rolling_summary.md").write_text(
        render_rolling_summary(comparison, selections, stability), encoding="utf-8"
    )
    print(f"Stage 5 rolling report: {output / 'stage5_rolling_summary.md'}")


if __name__ == "__main__":
    main()
