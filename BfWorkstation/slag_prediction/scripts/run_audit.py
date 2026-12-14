from __future__ import annotations

import argparse
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.data_loader import read_dataset
from slag_prediction.data_quality import write_quality_report


def main() -> None:
    parser = argparse.ArgumentParser(description="Run slag prediction data-quality audit.")
    parser.add_argument("--data", required=True, help="Path to Excel or CSV dataset.")
    parser.add_argument("--out", default=str(ROOT / "reports"), help="Output directory.")
    args = parser.parse_args()

    df = read_dataset(args.data)
    paths = write_quality_report(df, Path(args.data).name, args.out)
    print("Data quality audit completed.")
    for name, path in paths.items():
        print(f"{name}: {path}")


if __name__ == "__main__":
    main()

