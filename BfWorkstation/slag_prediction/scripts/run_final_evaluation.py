from __future__ import annotations

import argparse
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.config import load_config
from slag_prediction.final_evaluation import run_final_evaluation


def main() -> None:
    parser = argparse.ArgumentParser(description="Build the final v2 candidate gate and report.")
    parser.add_argument("--report-dir", required=True)
    parser.add_argument("--config", default=None)
    args = parser.parse_args()

    root = Path(args.report_dir)
    tables = root / "tables"
    candidates, bootstrap, report = run_final_evaluation(root, load_config(args.config).targets)
    candidates.to_csv(tables / "stage8_all_candidates.csv", index=False, encoding="utf-8-sig")
    bootstrap.to_csv(tables / "stage8_component_bootstrap.csv", index=False, encoding="utf-8-sig")
    (root / "FINAL_MODEL_DEVELOPMENT_REPORT.md").write_text(report, encoding="utf-8")
    print(f"Final report: {root / 'FINAL_MODEL_DEVELOPMENT_REPORT.md'}")


if __name__ == "__main__":
    main()
