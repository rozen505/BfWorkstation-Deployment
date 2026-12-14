from __future__ import annotations

import pandas as pd

from slag_prediction.data_loader import normalize_datetime, read_dataset


def test_normalize_datetime_accepts_pandas_string_dtype() -> None:
    values = pd.Series(["2025-04-01 12:30:00", "2025-04-02 08:15:00"], dtype="string")

    result = normalize_datetime(values)

    assert result.notna().all()
    assert result.iloc[0] == pd.Timestamp("2025-04-01 12:30:00")


def test_read_dataset_handles_semicolon_csv_with_decimal_comma(tmp_path) -> None:
    source = tmp_path / "prediction.csv"
    source.write_text(
        "DateBeg;lab_CaO_1;lab_SiO2_1\n"
        "01.04.2025 12:30:00;39,6;40,2\n",
        encoding="utf-8",
    )

    result = read_dataset(source)

    assert result.loc[0, "DateBeg"] == pd.Timestamp("2025-04-01 12:30:00")
    assert result.loc[0, "lab_CaO_1"] == 39.6
