from __future__ import annotations

import argparse
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.data_loader import read_dataset
from slag_prediction.production import SlagPredictionBundle


def main() -> None:
    parser = argparse.ArgumentParser(description="Generate slag composition predictions.")
    parser.add_argument("--model", required=True, help="Path to a trained joblib model.")
    parser.add_argument("--data", required=True, help="Path to an Excel or CSV export.")
    parser.add_argument("--out", required=True, help="Output .csv or .xlsx path.")
    args = parser.parse_args()

    bundle = SlagPredictionBundle.load(args.model)
    df = read_dataset(args.data)
    prediction = bundle.predict(df)
    output = Path(args.out)
    output.parent.mkdir(parents=True, exist_ok=True)
    if output.suffix.lower() == ".xlsx":
        prediction.to_excel(output, index=False)
    elif output.suffix.lower() == ".csv":
        prediction.to_csv(output, index=False, encoding="utf-8-sig")
    else:
        raise ValueError("Output must be .csv or .xlsx")
    print(f"Predictions written: {output}")


if __name__ == "__main__":
    main()
