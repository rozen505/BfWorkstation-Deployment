from __future__ import annotations

TARGETS = ["lab_CaO_1", "lab_SiO2_1", "lab_Al2O3_1", "lab_MgO_1"]

TIME_COLUMN = "DateBeg"

FORBIDDEN_COLUMNS = [
    *TARGETS,
    "sum_major",
    "sum_minor",
    "Si",
]

OXIDES = ["CaO", "SiO2", "Al2O3", "MgO"]

PROCESS_PREFIXES = [
    "OreLoad",
    "BlastTemperature",
    "NaturalGasFlow",
    "BlastFlowRate",
    "GasSharePercent",
    "HearthGasOutput",
    "HeatIndex",
    "BlastOxygenContent",
    "BlastHumidity",
]

