from __future__ import annotations

from pathlib import Path

import pandas as pd

from .schema import TIME_COLUMN


def read_dataset(path: str | Path, sheet_name: str | int | None = None) -> pd.DataFrame:
    source = Path(path)
    if not source.exists():
        raise FileNotFoundError(f"Dataset not found: {source}")

    if source.suffix.lower() in {".xlsx", ".xlsm", ".xls"}:
        df = pd.read_excel(source, sheet_name=0 if sheet_name is None else sheet_name)
    elif source.suffix.lower() in {".csv", ".txt"}:
        with source.open("r", encoding="utf-8-sig") as stream:
            header = stream.readline()
        separator = ";" if header.count(";") > header.count(",") else ","
        decimal = "," if separator == ";" else "."
        df = pd.read_csv(source, sep=separator, decimal=decimal)
    else:
        raise ValueError(f"Unsupported dataset format: {source.suffix}")

    return clean_dataset(df)


def clean_dataset(df: pd.DataFrame) -> pd.DataFrame:
    cleaned = df.copy()
    cleaned.columns = [str(col).strip() for col in cleaned.columns]
    unnamed = [col for col in cleaned.columns if col.startswith("Unnamed:")]
    if unnamed:
        cleaned = cleaned.drop(columns=unnamed)

    if TIME_COLUMN in cleaned.columns:
        cleaned[TIME_COLUMN] = normalize_datetime(cleaned[TIME_COLUMN])
        cleaned = cleaned.sort_values(TIME_COLUMN).reset_index(drop=True)

    return cleaned


def normalize_datetime(series: pd.Series) -> pd.Series:
    if pd.api.types.is_numeric_dtype(series.dtype):
        return pd.to_datetime(series, unit="D", origin="1899-12-30", errors="coerce")
    text = series.astype("string").str.strip()
    iso_mask = text.str.match(r"^\d{4}-\d{2}-\d{2}", na=False)
    result = pd.Series(pd.NaT, index=series.index, dtype="datetime64[ns]")
    result.loc[iso_mask] = pd.to_datetime(
        text.loc[iso_mask], errors="coerce", yearfirst=True
    )
    result.loc[~iso_mask] = pd.to_datetime(
        text.loc[~iso_mask], errors="coerce", dayfirst=True
    )
    return result


def safe_numeric_frame(df: pd.DataFrame, columns: list[str]) -> pd.DataFrame:
    data = {
        column: pd.to_numeric(df[column], errors="coerce")
        for column in columns
        if column in df.columns
    }
    return pd.DataFrame(data, index=df.index)
