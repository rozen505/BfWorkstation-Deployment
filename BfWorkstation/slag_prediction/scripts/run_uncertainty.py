from __future__ import annotations

import argparse
import sys
from pathlib import Path

import pandas as pd

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.config import load_config
from slag_prediction.uncertainty import history_predictions_to_component_long, render_uncertainty_summary, run_temporal_conformal


def main() -> None:
    parser = argparse.ArgumentParser(description="Build temporal conformal intervals for the component model.")
    parser.add_argument("--component-predictions")
    parser.add_argument("--history-predictions")
    parser.add_argument("--history-feature-set", default="v1_plus_central")
    parser.add_argument("--regimes", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--config", default=None)
    args = parser.parse_args()

    output = Path(args.out)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)
    config = load_config(args.config)
    if args.history_predictions:
        source_predictions = history_predictions_to_component_long(
            pd.read_csv(args.history_predictions), args.history_feature_set, config.targets
        )
    elif args.component_predictions:
        source_predictions = pd.read_csv(args.component_predictions)
    else:
        raise ValueError("Provide --component-predictions or --history-predictions")
    predictions, metrics, calibration = run_temporal_conformal(
        source_predictions,
        pd.read_csv(args.regimes),
        config.targets,
    )
    predictions.to_csv(tables / "stage7_conformal_predictions.csv", index=False, encoding="utf-8-sig")
    metrics.to_csv(tables / "stage7_interval_metrics.csv", index=False, encoding="utf-8-sig")
    calibration.to_csv(tables / "stage7_final_calibration.csv", index=False, encoding="utf-8-sig")
    (output / "stage7_uncertainty_summary.md").write_text(
        render_uncertainty_summary(metrics, calibration), encoding="utf-8"
    )
    print(f"Stage 7 uncertainty report: {output / 'stage7_uncertainty_summary.md'}")


if __name__ == "__main__":
    main()
