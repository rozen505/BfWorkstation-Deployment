from __future__ import annotations

import argparse
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset
from slag_prediction.data_quality import write_quality_report
from slag_prediction.experiments import (
    run_baselines,
    run_ridge_ablation,
    run_walk_forward,
    write_experiment_outputs,
)


def main() -> None:
    parser = argparse.ArgumentParser(description="Run full slag prediction audit and experiments.")
    parser.add_argument("--data", required=True, help="Path to Excel or CSV dataset.")
    parser.add_argument("--out", default=str(ROOT / "reports"), help="Output directory.")
    parser.add_argument("--config", default=None, help="Optional config JSON path.")
    parser.add_argument("--include-process", action="store_true", help="Include ASU TP process columns when present.")
    args = parser.parse_args()

    config = load_config(args.config)
    df = read_dataset(args.data)
    write_quality_report(df, Path(args.data).name, args.out)
    baseline_metrics = run_baselines(df, config)
    ridge_metrics = run_ridge_ablation(df, config, include_process=args.include_process)
    walk_forward_metrics, walk_forward_comparison, drift_profile = run_walk_forward(
        df,
        config,
        include_process=args.include_process,
    )
    paths = write_experiment_outputs(
        baseline_metrics,
        ridge_metrics,
        walk_forward_metrics,
        walk_forward_comparison,
        drift_profile,
        args.out,
    )

    print("Audit and experiments completed.")
    for name, path in paths.items():
        print(f"{name}: {path}")


if __name__ == "__main__":
    main()
