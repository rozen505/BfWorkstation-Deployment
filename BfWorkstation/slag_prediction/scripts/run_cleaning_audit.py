from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path
from typing import Any

import numpy as np
import pandas as pd

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.cleaning_quality import (
    build_basicity_variant_summary,
    build_cleaning_audit,
    build_correlation_summary,
    build_scenario_summary,
    fit_cleaning_thresholds,
)
from slag_prediction.data_loader import read_dataset


def main() -> None:
    parser = argparse.ArgumentParser(
        description="Audit slag lab data before Ridge/RNN model comparison."
    )
    parser.add_argument("--data", required=True, help="Source Excel or CSV file.")
    parser.add_argument("--out", required=True, help="Output JSON payload.")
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
    args = parser.parse_args()

    source = Path(args.data).resolve()
    output = Path(args.out).resolve()
    frame = read_dataset(source)
    frame["source_excel_row"] = frame.index + 2
    frame = _filter_interval(frame, "DateBeg", args.date_from, args.date_to)
    thresholds = fit_cleaning_thresholds(frame)
    audit = build_cleaning_audit(frame, thresholds)
    basicity = build_basicity_variant_summary(frame)
    correlations = build_correlation_summary(audit)
    scenarios = build_scenario_summary(audit)
    top_review = audit.sort_values(
        ["exclude_recommended", "review_score"], ascending=[False, False]
    ).head(150)

    payload = {
        "source": str(source),
        "generated_by": "scripts/run_cleaning_audit.py",
        "thresholds": thresholds.to_dict(),
        "key_findings": _key_findings(audit, correlations),
        "test_summary": _test_summary(audit),
        "scenario_summary": _records(scenarios),
        "basicity_variants": _records(basicity),
        "correlations": _records(correlations),
        "row_audit": _records(audit),
        "top_review": _records(top_review),
    }
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(payload, ensure_ascii=False, indent=2), encoding="utf-8")
    print(
        json.dumps(
            {
                "rows": len(audit),
                "recommended_excluded": int(audit["exclude_recommended"].sum()),
                "recommended_kept": int((~audit["exclude_recommended"]).sum()),
                "output": str(output),
            },
            ensure_ascii=False,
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
            end += pd.Timedelta(days=1) - pd.Timedelta(microseconds=1)
        mask &= dates.le(end)
    filtered = frame.loc[mask].copy().reset_index(drop=True)
    if filtered.empty:
        raise ValueError("The requested date interval contains no rows")
    return filtered


def _key_findings(audit: pd.DataFrame, correlations: pd.DataFrame) -> list[dict[str, Any]]:
    cao_corr = float(
        correlations.loc[correlations["component"] == "CaO", "corr_sum_raw"].iloc[0]
    )
    return [
        {
            "finding": "Slag basicity is higher than aggregate burden basicity",
            "value": float((audit["basicity_delta"] > 0).mean()),
            "interpretation": (
                "The rule holds for only part of the data and cannot be used as a hard deletion rule."
            ),
        },
        {
            "finding": "Median sum of four major oxides",
            "value": float(audit["slag_sum_major"].median()),
            "interpretation": "Used as the closure-normalization reference for this audit.",
        },
        {
            "finding": "Correlation between CaO and the four-oxide sum",
            "value": cao_corr,
            "interpretation": (
                "Supports a laboratory-scale effect, but part of the correlation is mechanical because CaO is included in the sum."
            ),
        },
        {
            "finding": "Recommended excluded share",
            "value": float(audit["exclude_recommended"].mean()),
            "interpretation": (
                "Hard-invalid rows plus rows confirmed by at least two of three independent 10% tests."
            ),
        },
    ]


def _test_summary(audit: pd.DataFrame) -> list[dict[str, Any]]:
    definitions = [
        (
            "Basicity physical warning",
            "basicity_physics_warning",
            "Slag CaO/SiO2 is not higher than aggregate burden CaO/SiO2.",
            "review_only",
        ),
        (
            "Basicity largest 5%",
            "basicity_top_5",
            "Largest robust deviations from the expected basicity delta.",
            "sensitivity",
        ),
        (
            "Basicity largest 10%",
            "basicity_top_10",
            "Broader teacher-proposed basicity sensitivity set.",
            "sensitivity",
        ),
        (
            "Laboratory sum outside 95-100%",
            "sum_physical_warning",
            "Four major oxides produce a physically suspicious total.",
            "high",
        ),
        (
            "Laboratory sum tails 5%",
            "sum_tail_5",
            "Bottom 2.5% and top 2.5% of the four-oxide sum.",
            "sensitivity",
        ),
        (
            "Laboratory sum tails 10%",
            "sum_tail_10",
            "Bottom 5% and top 5% of the four-oxide sum.",
            "sensitivity",
        ),
        (
            "Local composition jump 5%",
            "local_top_5",
            "Largest multicomponent deviations from a centered seven-release median after closure normalization.",
            "review_only",
        ),
        (
            "Local composition jump 10%",
            "local_top_10",
            "Broader local discontinuity sensitivity set.",
            "review_only",
        ),
        (
            "Consensus 5%",
            "consensus_5",
            "At least two of the strict 5% tests agree.",
            "high_confidence",
        ),
        (
            "Consensus 10%",
            "consensus_10",
            "At least two of the 10% tests agree.",
            "recommended_candidate",
        ),
        (
            "Recommended exclusion",
            "exclude_recommended",
            "Hard-invalid or consensus-10 row.",
            "model_training_mask",
        ),
    ]
    rows = []
    for name, column, meaning, role in definitions:
        rows.append(
            {
                "test": name,
                "column": column,
                "flagged_rows": int(audit[column].sum()),
                "flagged_share": float(audit[column].mean()),
                "role": role,
                "meaning": meaning,
            }
        )
    return rows


def _records(frame: pd.DataFrame) -> list[dict[str, Any]]:
    clean = frame.replace({np.nan: None, np.inf: None, -np.inf: None}).copy()
    for column in clean.columns:
        if pd.api.types.is_datetime64_any_dtype(clean[column]):
            clean[column] = clean[column].dt.strftime("%Y-%m-%dT%H:%M:%S")
    return clean.to_dict(orient="records")


if __name__ == "__main__":
    main()
