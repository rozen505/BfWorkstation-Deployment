from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

import pandas as pd

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset
from slag_prediction.operating_regimes import (
    run_operating_regime_study,
    write_operating_regime_outputs,
)


def main() -> None:
    parser = argparse.ArgumentParser(
        description="Compare global and regime-aware Ridge strategies on a time interval."
    )
    parser.add_argument("--data", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--config", default=None)
    parser.add_argument("--date-from", default=None)
    parser.add_argument("--date-to", default=None)
    parser.add_argument("--min-regime-train-rows", type=int, default=80)
    args = parser.parse_args()

    source = Path(args.data).resolve()
    config = load_config(args.config)
    frame = read_dataset(source)
    frame["source_excel_row"] = frame.index + 2
    frame = _filter_interval(frame, config.time_column, args.date_from, args.date_to)
    result = run_operating_regime_study(
        frame, config, min_regime_train_rows=args.min_regime_train_rows
    )
    paths = write_operating_regime_outputs(result, args.out, source)
    print(
        json.dumps(
            {
                **result.summary,
                "output_dir": str(Path(args.out).resolve()),
                "payload": str(paths["payload"].resolve()),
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
    dates = pd.to_datetime(frame[time_column], errors="coerce")
    mask = dates.notna()
    if date_from:
        mask &= dates.ge(pd.Timestamp(date_from))
    if date_to:
        end = pd.Timestamp(date_to)
        if end == end.normalize():
            end += pd.Timedelta(days=1) - pd.Timedelta(microseconds=1)
        mask &= dates.le(end)
    filtered = frame.loc[mask].copy().reset_index(drop=True)
    if filtered.empty:
        raise ValueError("The requested date interval contains no rows")
    return filtered


if __name__ == "__main__":
    main()
