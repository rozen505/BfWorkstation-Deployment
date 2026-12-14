from __future__ import annotations

import json
from dataclasses import dataclass
from pathlib import Path

from .schema import FORBIDDEN_COLUMNS, TARGETS, TIME_COLUMN


@dataclass(frozen=True)
class SplitConfig:
    train_fraction: float = 0.6
    validation_fraction: float = 0.2
    test_fraction: float = 0.2


@dataclass(frozen=True)
class WalkForwardConfig:
    n_splits: int = 5
    min_train_fraction: float = 0.5
    tuning_fraction: float = 0.2


@dataclass(frozen=True)
class ProjectConfig:
    targets: list[str]
    forbidden_columns: list[str]
    time_column: str
    split: SplitConfig
    walk_forward: WalkForwardConfig
    ridge_alphas: list[float]
    delay_threshold_minutes: int = 120
    shutdown_threshold_minutes: int = 480


def project_root() -> Path:
    return Path(__file__).resolve().parents[2]


def load_config(path: str | Path | None = None) -> ProjectConfig:
    config_path = Path(path) if path else project_root() / "config" / "default.json"
    if not config_path.exists():
        return ProjectConfig(
            targets=TARGETS,
            forbidden_columns=FORBIDDEN_COLUMNS,
            time_column=TIME_COLUMN,
            split=SplitConfig(),
            walk_forward=WalkForwardConfig(),
            ridge_alphas=[0.01, 0.1, 1.0, 3.0, 10.0, 30.0, 100.0, 300.0, 1000.0],
        )

    raw = json.loads(config_path.read_text(encoding="utf-8"))
    split_raw = raw.get("split", {})
    walk_forward_raw = raw.get("walk_forward", {})
    return ProjectConfig(
        targets=list(raw.get("targets", TARGETS)),
        forbidden_columns=list(raw.get("forbidden_columns", FORBIDDEN_COLUMNS)),
        time_column=str(raw.get("time_column", TIME_COLUMN)),
        split=SplitConfig(
            train_fraction=float(split_raw.get("train_fraction", 0.6)),
            validation_fraction=float(split_raw.get("validation_fraction", 0.2)),
            test_fraction=float(split_raw.get("test_fraction", 0.2)),
        ),
        walk_forward=WalkForwardConfig(
            n_splits=int(walk_forward_raw.get("n_splits", 5)),
            min_train_fraction=float(walk_forward_raw.get("min_train_fraction", 0.5)),
            tuning_fraction=float(walk_forward_raw.get("tuning_fraction", 0.2)),
        ),
        ridge_alphas=[float(x) for x in raw.get("ridge_alphas", [0.01, 0.1, 1.0, 10.0, 100.0])],
        delay_threshold_minutes=int(raw.get("delay_threshold_minutes", 120)),
        shutdown_threshold_minutes=int(raw.get("shutdown_threshold_minutes", 480)),
    )
