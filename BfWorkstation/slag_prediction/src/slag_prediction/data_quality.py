from __future__ import annotations

from pathlib import Path

import numpy as np
import pandas as pd

from .schema import FORBIDDEN_COLUMNS, OXIDES, TARGETS, TIME_COLUMN


def build_column_dictionary(df: pd.DataFrame) -> pd.DataFrame:
    rows = []
    for column in df.columns:
        role = infer_column_role(column)
        numeric = pd.to_numeric(df[column], errors="coerce")
        rows.append(
            {
                "column": column,
                "role": role,
                "dtype": str(df[column].dtype),
                "non_null": int(df[column].notna().sum()),
                "null_rate": float(df[column].isna().mean()),
                "zero_rate_numeric": float((numeric == 0).mean()) if numeric.notna().any() else np.nan,
                "min_numeric": float(numeric.min()) if numeric.notna().any() else np.nan,
                "max_numeric": float(numeric.max()) if numeric.notna().any() else np.nan,
            }
        )
    return pd.DataFrame(rows)


def infer_column_role(column: str) -> str:
    if column == TIME_COLUMN:
        return "time_key"
    if column in TARGETS:
        return "target_current_slag"
    if column in FORBIDDEN_COLUMNS:
        return "forbidden_or_leakage_candidate"
    if column.startswith("lab_"):
        return "lagged_slag_lab"
    if column.startswith("interval_"):
        return "release_interval"
    if column.startswith("exist_"):
        return "lag_available_flag"
    if column in {"Si2", "Si3", "Si4"}:
        return "lagged_cast_iron_si"
    if any(column == f"{oxide}_{lag}" for oxide in OXIDES for lag in range(1, 8)):
        return "burden_oxide_lag"
    if column.startswith(("OreLoad_", "Blast", "NaturalGas", "GasShare", "HearthGas", "HeatIndex")):
        return "process_asutp"
    return "other"


def quality_summary(df: pd.DataFrame, source_name: str) -> dict[str, object]:
    summary: dict[str, object] = {
        "source": source_name,
        "rows": int(len(df)),
        "columns": int(df.shape[1]),
        "duplicate_rows": int(df.duplicated().sum()),
    }
    if TIME_COLUMN in df.columns:
        dates = pd.to_datetime(df[TIME_COLUMN], errors="coerce")
        summary.update(
            {
                "date_min": dates.min().isoformat() if dates.notna().any() else None,
                "date_max": dates.max().isoformat() if dates.notna().any() else None,
                "date_nulls": int(dates.isna().sum()),
                "date_monotonic": bool(dates.is_monotonic_increasing),
                "duplicate_DateBeg": int(dates.duplicated().sum()),
            }
        )

    present_targets = [target for target in TARGETS if target in df.columns]
    summary["targets_present"] = ",".join(present_targets)
    summary["forbidden_present"] = ",".join([col for col in FORBIDDEN_COLUMNS if col in df.columns])
    summary["missing_targets"] = ",".join([target for target in TARGETS if target not in df.columns])
    return summary


def issue_table(df: pd.DataFrame) -> pd.DataFrame:
    rows: list[dict[str, object]] = []
    add_issue = rows.append

    if TIME_COLUMN in df.columns:
        dates = pd.to_datetime(df[TIME_COLUMN], errors="coerce")
        if dates.isna().any():
            add_issue(
                issue(
                    "DateBeg has null/unparseable values",
                    int(dates.isna().sum()),
                    float(dates.isna().mean()),
                    "high",
                    "Rows with unknown release time cannot be safely used in time validation.",
                )
            )
        if not dates.is_monotonic_increasing:
            add_issue(
                issue(
                    "DateBeg is not sorted increasingly",
                    None,
                    None,
                    "high",
                    "Temporal split assumes chronological order; sorting is required before modeling.",
                )
            )
        duplicate_dates = int(dates.duplicated().sum())
        if duplicate_dates:
            add_issue(
                issue(
                    "Duplicate DateBeg values",
                    duplicate_dates,
                    float(duplicate_dates / len(df)),
                    "medium",
                    "Duplicate release timestamps can indicate mixed grain or repeated exports.",
                )
            )

    for target in TARGETS:
        if target not in df.columns:
            add_issue(issue(f"Missing target {target}", None, None, "critical", "Target is required for model evaluation."))
            continue
        values = pd.to_numeric(df[target], errors="coerce")
        if values.isna().any():
            add_issue(issue(f"Target {target} has nulls", int(values.isna().sum()), float(values.isna().mean()), "high", "Rows must be removed or target quality resolved."))
        if (values <= 0).any():
            count = int((values <= 0).sum())
            add_issue(issue(f"Target {target} has non-positive values", count, float(count / len(df)), "high", "Slag composition percentages should be positive."))

    for column in ["sum_major", "sum_minor", "Si"]:
        if column in df.columns:
            add_issue(
                issue(
                    f"Forbidden-by-default column present: {column}",
                    int(df[column].notna().sum()),
                    float(df[column].notna().mean()),
                    "high",
                    "This field may be unavailable at prediction time or derived from current output.",
                )
            )

    if "sum_major" in df.columns and all(target in df.columns for target in TARGETS):
        target_sum = df[TARGETS].apply(pd.to_numeric, errors="coerce").sum(axis=1)
        diff = (pd.to_numeric(df["sum_major"], errors="coerce") - target_sum).abs()
        close_count = int((diff < 1e-9).sum())
        if close_count:
            add_issue(
                issue(
                    "sum_major equals current target sum",
                    close_count,
                    float(close_count / len(df)),
                    "critical",
                    "Using sum_major would leak the current slag lab result into the model.",
                )
            )

    for i in range(1, 4):
        column = f"interval_{i}"
        if column in df.columns:
            values = pd.to_numeric(df[column], errors="coerce")
            negative = int((values < 0).sum())
            if negative:
                add_issue(issue(f"{column} has negative values", negative, float(negative / len(df)), "medium", "Check release matching and interval calculation."))
            long_shutdown = int((values > 480).sum())
            if long_shutdown:
                add_issue(issue(f"{column} has values above 8 hours", long_shutdown, float(long_shutdown / len(df)), "medium", "Long stops should be flagged and evaluated separately."))

    for i in range(1, 4):
        exist = f"exist_{i}"
        lag = i + 1
        lab_cols = [f"lab_{oxide}_{lag}" for oxide in OXIDES if f"lab_{oxide}_{lag}" in df.columns]
        if exist in df.columns and lab_cols:
            exist_values = pd.to_numeric(df[exist], errors="coerce")
            lab_sum = df[lab_cols].apply(pd.to_numeric, errors="coerce").abs().sum(axis=1)
            impossible = int(((exist_values == 1) & (lab_sum == 0)).sum())
            if impossible:
                add_issue(issue(f"{exist}=1 but lagged lab values are all zero", impossible, float(impossible / len(df)), "medium", "Availability flags and imputation rules may disagree."))

    return pd.DataFrame(rows)


def issue(name: str, count: int | None, rate: float | None, severity: str, impact: str) -> dict[str, object]:
    return {
        "issue": name,
        "count": count,
        "rate": rate,
        "severity": severity,
        "impact": impact,
    }


def write_quality_report(
    df: pd.DataFrame,
    source_name: str,
    output_dir: str | Path,
) -> dict[str, Path]:
    output = Path(output_dir)
    tables = output / "tables"
    tables.mkdir(parents=True, exist_ok=True)

    summary_df = pd.DataFrame([quality_summary(df, source_name)])
    dictionary_df = build_column_dictionary(df)
    issues_df = issue_table(df)

    summary_path = tables / "data_quality_summary.csv"
    dictionary_path = tables / "column_dictionary.csv"
    issues_path = tables / "data_quality_issues.csv"
    report_path = output / "data_quality_report.md"

    summary_df.to_csv(summary_path, index=False, encoding="utf-8-sig")
    dictionary_df.to_csv(dictionary_path, index=False, encoding="utf-8-sig")
    issues_df.to_csv(issues_path, index=False, encoding="utf-8-sig")
    report_path.write_text(render_quality_markdown(summary_df, issues_df, dictionary_df), encoding="utf-8")

    return {
        "summary": summary_path,
        "dictionary": dictionary_path,
        "issues": issues_path,
        "report": report_path,
    }


def render_quality_markdown(summary: pd.DataFrame, issues: pd.DataFrame, dictionary: pd.DataFrame) -> str:
    row = summary.iloc[0].to_dict()
    lines = [
        "# Data Quality Report",
        "",
        "## Dataset and Grain",
        "",
        f"- Source: `{row.get('source')}`",
        f"- Rows: {row.get('rows')}",
        f"- Columns: {row.get('columns')}",
        f"- Date range: {row.get('date_min')} .. {row.get('date_max')}",
        f"- Duplicate rows: {row.get('duplicate_rows')}",
        f"- Duplicate `DateBeg`: {row.get('duplicate_DateBeg')}",
        f"- Targets present: `{row.get('targets_present')}`",
        "",
        "Assumed grain: one row per furnace release (`DateBeg`).",
        "",
        "## Findings",
        "",
    ]
    if issues.empty:
        lines.append("No blocking data-quality issues found by the first-pass checks.")
    else:
        for _, item in issues.iterrows():
            rate = item["rate"]
            rate_text = "" if pd.isna(rate) else f" ({rate:.1%})"
            lines.extend(
                [
                    f"### {item['severity'].upper()}: {item['issue']}",
                    "",
                    f"- Evidence: {item['count']}{rate_text}",
                    f"- Impact: {item['impact']}",
                    "",
                ]
            )

    role_counts = dictionary["role"].value_counts().reset_index()
    role_counts.columns = ["role", "columns"]
    lines.extend(
        [
            "## Column Role Counts",
            "",
            markdown_table(role_counts),
            "",
            "## Recommended Next Checks",
            "",
            "- Confirm the exact prediction moment: before/current release start, at release end, or after cast iron lab.",
            "- Keep `sum_major`, `sum_minor`, current targets, and current `Si` out of production-time feature sets until availability is proven.",
            "- Investigate negative intervals and long interval outliers before interpreting stop-related model errors.",
            "- Compare the same feature sets on the same time holdout before changing C# feature preparation.",
            "",
        ]
    )
    return "\n".join(lines)


def markdown_table(df: pd.DataFrame) -> str:
    if df.empty:
        return "_No rows._"
    string_df = df.astype(str)
    columns = list(string_df.columns)
    header = "| " + " | ".join(columns) + " |"
    separator = "| " + " | ".join(["---"] * len(columns)) + " |"
    rows = ["| " + " | ".join(row) + " |" for row in string_df.to_numpy()]
    return "\n".join([header, separator, *rows])
