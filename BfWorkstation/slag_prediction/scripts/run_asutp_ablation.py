from __future__ import annotations

import argparse
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.asutp_experiments import asutp_availability_report, render_asutp_summary, run_asutp_group_ablation
from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset


def main() -> None:
    parser = argparse.ArgumentParser(description="Run staged ASU TP feature-group ablation.")
    parser.add_argument("--data", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--config", default=None)
    args = parser.parse_args()

    output = Path(args.out)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)
    df = read_dataset(args.data)
    metrics, comparison, selections = run_asutp_group_ablation(df, load_config(args.config))
    availability = asutp_availability_report(df)
    metrics.to_csv(tables / "stage6_asutp_metrics.csv", index=False, encoding="utf-8-sig")
    comparison.to_csv(tables / "stage6_asutp_comparison.csv", index=False, encoding="utf-8-sig")
    selections.to_csv(tables / "stage6_asutp_selections.csv", index=False, encoding="utf-8-sig")
    availability.to_csv(tables / "stage6_asutp_availability.csv", index=False, encoding="utf-8-sig")
    (output / "stage6_asutp_summary.md").write_text(
        render_asutp_summary(comparison, selections, availability), encoding="utf-8"
    )
    print(f"Stage 6 ASU TP report: {output / 'stage6_asutp_summary.md'}")


if __name__ == "__main__":
    main()
