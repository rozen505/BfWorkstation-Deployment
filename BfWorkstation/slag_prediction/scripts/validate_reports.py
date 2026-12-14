from __future__ import annotations

import argparse
from pathlib import Path

import numpy as np
import pandas as pd


WIN_TOLERANCE = 1e-12


def validate_report(report_dir: str | Path) -> None:
    root = Path(report_dir)
    metrics = pd.read_csv(root / "tables" / "walk_forward_metrics.csv")
    comparison = pd.read_csv(root / "tables" / "walk_forward_comparison.csv")

    if metrics["fold"].nunique() < 2:
        raise ValueError(f"{root}: expected at least two walk-forward folds")

    boundaries = metrics[["fold", "train_end", "evaluation_start"]].drop_duplicates()
    train_end = pd.to_datetime(boundaries["train_end"])
    evaluation_start = pd.to_datetime(boundaries["evaluation_start"])
    if not (train_end < evaluation_start).all():
        raise ValueError(f"{root}: training data overlaps a future evaluation block")

    baseline = metrics[metrics["model"] == "last_available_slag"][
        ["fold", "target", "mae", "rmse"]
    ].rename(columns={"mae": "baseline_mae", "rmse": "baseline_rmse"})

    for row in comparison.itertuples(index=False):
        group = metrics[
            (metrics["model"] == row.model)
            & (metrics["feature_set"] == row.feature_set)
            & (metrics["target"] == row.target)
        ].merge(baseline, on=["fold", "target"], how="inner", validate="one_to_one")
        if len(group) != row.folds:
            raise ValueError(f"{root}: incomplete folds for {row.model}/{row.feature_set}/{row.target}")

        weights = group["n"].to_numpy(dtype=float)
        weighted_mae = float(np.average(group["mae"], weights=weights))
        baseline_mae = float(np.average(group["baseline_mae"], weights=weights))
        weighted_rmse = float(np.sqrt(np.average(group["rmse"] ** 2, weights=weights)))
        baseline_rmse = float(np.sqrt(np.average(group["baseline_rmse"] ** 2, weights=weights)))
        folds_won = int(((group["mae"] - group["baseline_mae"]) < -WIN_TOLERANCE).sum())

        checks = {
            "weighted_mae": (weighted_mae, row.weighted_mae),
            "baseline_weighted_mae": (baseline_mae, row.baseline_weighted_mae),
            "mae_delta_vs_last": (weighted_mae - baseline_mae, row.mae_delta_vs_last),
            "weighted_rmse": (weighted_rmse, row.weighted_rmse),
            "baseline_weighted_rmse": (baseline_rmse, row.baseline_weighted_rmse),
            "rmse_delta_vs_last": (weighted_rmse - baseline_rmse, row.rmse_delta_vs_last),
        }
        for name, (actual, saved) in checks.items():
            if not np.isclose(actual, saved, rtol=1e-10, atol=1e-12):
                raise ValueError(f"{root}: {name} mismatch for {row.model}/{row.feature_set}/{row.target}")
        if folds_won != row.folds_won_mae:
            raise ValueError(f"{root}: fold win count mismatch for {row.model}/{row.feature_set}/{row.target}")


def main() -> None:
    parser = argparse.ArgumentParser(description="Validate saved walk-forward reports.")
    parser.add_argument("reports", nargs="+", help="One or more report directories.")
    args = parser.parse_args()

    for report in args.reports:
        validate_report(report)
        print(f"Validated: {report}")


if __name__ == "__main__":
    main()
