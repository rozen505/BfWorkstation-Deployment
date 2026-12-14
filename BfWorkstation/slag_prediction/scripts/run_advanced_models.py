from __future__ import annotations

import argparse
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.advanced_experiments import run_advanced_walk_forward, write_advanced_outputs
from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset


def main() -> None:
    parser = argparse.ArgumentParser(description="Run residual slag prediction model candidates.")
    parser.add_argument("--data", required=True, help="Path to Excel or CSV dataset.")
    parser.add_argument("--out", required=True, help="Output report directory.")
    parser.add_argument("--config", default=None, help="Optional config JSON path.")
    parser.add_argument("--include-process", action="store_true", help="Include compact ASU TP summaries.")
    args = parser.parse_args()

    config = load_config(args.config)
    df = read_dataset(args.data)
    outputs = run_advanced_walk_forward(df, config, include_process=args.include_process)
    paths = write_advanced_outputs(*outputs, args.out)

    print("Advanced model experiments completed.")
    for name, path in paths.items():
        print(f"{name}: {path}")


if __name__ == "__main__":
    main()
