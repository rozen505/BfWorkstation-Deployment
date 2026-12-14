from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

import pandas as pd

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.config import load_config
from slag_prediction.cross_furnace_study import (
    run_cross_furnace_study,
    write_cross_furnace_outputs,
)
from slag_prediction.data_loader import read_dataset
from slag_prediction.production import SlagPredictionBundle


def main() -> None:
    parser = argparse.ArgumentParser(
        description="Compare local, transferred and pooled Ridge models for two furnaces."
    )
    parser.add_argument("--furnace-1", required=True)
    parser.add_argument("--furnace-2", required=True)
    parser.add_argument(
        "--out",
        default=str(ROOT / "reports" / "cross_furnace_study"),
    )
    parser.add_argument("--config", default=None)
    parser.add_argument(
        "--date-from",
        default=None,
        help="Optional inclusive interval start in ISO format.",
    )
    parser.add_argument(
        "--date-to",
        default=None,
        help="Optional inclusive interval end in ISO format.",
    )
    parser.add_argument(
        "--current-model",
        default=str(ROOT / "models" / "slag_residual_ridge_v2.joblib"),
        help="Optional saved model to evaluate unchanged on furnace 2.",
    )
    args = parser.parse_args()

    furnace_1_path = Path(args.furnace_1).resolve()
    furnace_2_path = Path(args.furnace_2).resolve()
    current_model_path = Path(args.current_model).resolve() if args.current_model else None
    current_bundle = (
        SlagPredictionBundle.load(str(current_model_path))
        if current_model_path is not None and current_model_path.exists()
        else None
    )
    furnace_1 = _filter_interval(
        read_dataset(furnace_1_path), "DateBeg", args.date_from, args.date_to
    )
    furnace_2 = _filter_interval(
        read_dataset(furnace_2_path), "DateBeg", args.date_from, args.date_to
    )
    result = run_cross_furnace_study(
        furnace_1,
        furnace_2,
        load_config(args.config),
        current_bundle=current_bundle,
    )
    paths = write_cross_furnace_outputs(
        result,
        args.out,
        furnace_1_path,
        furnace_2_path,
    )
    print(
        json.dumps(
            {
                **result.summary,
                "output_dir": str(Path(args.out).resolve()),
                "payload": str(paths["payload"].resolve()),
                "experimental_model": str(paths["model"].resolve()),
            },
            ensure_ascii=False,
            indent=2,
        )
    )


def _filter_interval(
    frame: pd.DataFrame,
    time_column: str,
    date_from: str | None,
    date_to: str | None,
) -> pd.DataFrame:
    if not date_from and not date_to:
        return frame
    dates = pd.to_datetime(frame[time_column], errors="coerce")
    mask = dates.notna()
    if date_from:
        mask &= dates.ge(pd.Timestamp(date_from))
    if date_to:
        end = pd.Timestamp(date_to)
        if end == end.normalize():
            end = end + pd.Timedelta(days=1) - pd.Timedelta(microseconds=1)
        mask &= dates.le(end)
    filtered = frame.loc[mask].copy().reset_index(drop=True)
    if filtered.empty:
        raise ValueError("The requested date interval contains no rows")
    return filtered


if __name__ == "__main__":
    main()
