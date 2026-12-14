from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

import pandas as pd

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.cleaned_model_comparison import (
    run_cleaned_model_comparison,
    write_cleaned_comparison_outputs,
)
from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset
from slag_prediction.recurrent_models import (
    GRUConfig,
    default_gru_candidates,
    default_lstm_candidates,
)


def main() -> None:
    parser = argparse.ArgumentParser(
        description="Compare Ridge v2, residual GRU and LSTM on a cleaned time interval."
    )
    parser.add_argument("--data", required=True, help="Source prediction Excel or CSV.")
    parser.add_argument(
        "--out",
        default=str(ROOT / "reports" / "cleaned_model_comparison"),
        help="Output directory.",
    )
    parser.add_argument("--config", default=None)
    parser.add_argument(
        "--date-from",
        default=None,
        help="Optional inclusive interval start in ISO format (YYYY-MM-DD).",
    )
    parser.add_argument(
        "--date-to",
        default=None,
        help="Optional inclusive interval end in ISO format (YYYY-MM-DD).",
    )
    parser.add_argument(
        "--expected-cleaned-rows",
        type=int,
        default=None,
        help="Optional guard for a previously fixed cleaning mask.",
    )
    parser.add_argument(
        "--quick",
        action="store_true",
        help="Use one short GRU and LSTM candidate for smoke testing only.",
    )
    args = parser.parse_args()

    source = Path(args.data).resolve()
    config = load_config(args.config)
    frame = read_dataset(source)
    frame["source_excel_row"] = frame.index + 2
    frame = _filter_interval(frame, config.time_column, args.date_from, args.date_to)
    gru_candidates = _quick_gru_candidates() if args.quick else default_gru_candidates()
    lstm_candidates = _quick_lstm_candidates() if args.quick else default_lstm_candidates()
    result = run_cleaned_model_comparison(
        frame,
        config,
        gru_candidates=gru_candidates,
        lstm_candidates=lstm_candidates,
        expected_cleaned_rows=args.expected_cleaned_rows,
    )
    paths = write_cleaned_comparison_outputs(result, args.out, source)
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


def _quick_gru_candidates() -> list[GRUConfig]:
    return [
        GRUConfig(
            "gru_quick",
            lookback=4,
            hidden_size=8,
            max_epochs=12,
            patience=4,
            min_epochs=4,
        )
    ]


def _quick_lstm_candidates() -> list[GRUConfig]:
    return [
        GRUConfig(
            "lstm_quick",
            lookback=4,
            hidden_size=8,
            max_epochs=12,
            patience=4,
            min_epochs=4,
            cell_type="lstm",
        )
    ]


if __name__ == "__main__":
    main()
