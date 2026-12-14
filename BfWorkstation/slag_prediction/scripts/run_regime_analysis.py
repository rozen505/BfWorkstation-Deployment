from __future__ import annotations

import argparse
import sys
from pathlib import Path

import pandas as pd

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset
from slag_prediction.regime_analysis import render_regime_summary, run_regime_analysis


def main() -> None:
    parser = argparse.ArgumentParser(description="Evaluate slag prediction in special operating regimes.")
    parser.add_argument("--data", required=True)
    parser.add_argument("--component-predictions", required=True)
    parser.add_argument("--reference-predictions", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--config", default=None)
    args = parser.parse_args()

    output = Path(args.out)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)
    results = run_regime_analysis(
        read_dataset(args.data),
        pd.read_csv(args.component_predictions),
        pd.read_csv(args.reference_predictions),
        load_config(args.config),
    )
    regimes, counts, metrics, fold_metrics, comparison, predictions = results
    regimes.to_csv(tables / "stage4_regime_rows.csv", index=False, encoding="utf-8-sig")
    counts.to_csv(tables / "stage4_regime_counts.csv", index=False, encoding="utf-8-sig")
    metrics.to_csv(tables / "stage4_regime_metrics.csv", index=False, encoding="utf-8-sig")
    fold_metrics.to_csv(tables / "stage4_regime_fold_metrics.csv", index=False, encoding="utf-8-sig")
    comparison.to_csv(tables / "stage4_regime_feature_ablation.csv", index=False, encoding="utf-8-sig")
    predictions.to_csv(tables / "stage4_combined_predictions.csv", index=False, encoding="utf-8-sig")
    (output / "stage4_regime_summary.md").write_text(
        render_regime_summary(counts, metrics, comparison), encoding="utf-8"
    )
    print(f"Stage 4 regime report: {output / 'stage4_regime_summary.md'}")


if __name__ == "__main__":
    main()
