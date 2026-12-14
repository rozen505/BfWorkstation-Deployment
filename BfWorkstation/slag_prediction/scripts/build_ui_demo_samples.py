from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

import pandas as pd


ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.api import SlagPredictionInput  # noqa: E402
from slag_prediction.data_loader import read_dataset  # noqa: E402
from slag_prediction.schema import OXIDES, TARGETS  # noqa: E402


def main() -> None:
    parser = argparse.ArgumentParser(
        description="Build anonymized UI examples from the latest complete dataset rows."
    )
    parser.add_argument("--data", required=True)
    parser.add_argument(
        "--out",
        default=ROOT / "src" / "slag_prediction" / "web" / "demo-samples.json",
    )
    parser.add_argument("--count", type=int, default=3)
    args = parser.parse_args()

    frame = read_dataset(args.data)
    input_fields = list(SlagPredictionInput.model_fields)
    samples = []
    selected: list[tuple[pd.Series, dict[str, object]]] = []
    for _, row in frame.iloc[::-1].iterrows():
        if row[TARGETS].isna().any():
            continue
        if any(int(row[f"exist_{index}"]) != 1 for index in range(1, 4)):
            continue
        record = {field: _json_value(row[field]) for field in input_fields}
        for flag_index, lag in ((1, 2), (2, 3), (3, 4)):
            if int(record[f"exist_{flag_index}"]) == 0:
                for oxide in OXIDES:
                    record[f"lab_{oxide}_{lag}"] = None
        try:
            SlagPredictionInput.model_validate(record)
        except ValueError:
            continue
        selected.append((row, record))
        if len(selected) == args.count:
            break

    if len(selected) < args.count:
        raise ValueError(
            f"Only {len(selected)} valid rows with three previous analyses are available"
        )

    for position, (row, record) in enumerate(reversed(selected), start=1):
        actual = {
            oxide: round(float(row[target]), 2) for oxide, target in zip(OXIDES, TARGETS)
        }
        samples.append(
            {
                "id": f"real-release-{position}",
                "label": f"Реальный выпуск {position} · {row['DateBeg']:%d.%m.%Y %H:%M}",
                "record": record,
                "actual": actual,
            }
        )

    output = Path(args.out)
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(
        json.dumps({"samples": samples}, ensure_ascii=False, indent=2),
        encoding="utf-8",
    )
    print(f"saved {len(samples)} samples: {output}")


def _json_value(value: object) -> object:
    if isinstance(value, pd.Timestamp):
        return value.isoformat()
    if pd.isna(value):
        return None
    if hasattr(value, "item"):
        value = value.item()
    if isinstance(value, float):
        return round(value, 2)
    return value


if __name__ == "__main__":
    main()
