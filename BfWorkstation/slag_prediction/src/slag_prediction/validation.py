from __future__ import annotations

from dataclasses import dataclass

import pandas as pd


@dataclass(frozen=True)
class TimeSplit:
    train: pd.Index
    validation: pd.Index
    test: pd.Index


@dataclass(frozen=True)
class WalkForwardSplit:
    fold: int
    train: pd.Index
    tuning_train: pd.Index
    tuning_validation: pd.Index
    evaluation: pd.Index


def time_holdout_split(
    df: pd.DataFrame,
    train_fraction: float = 0.6,
    validation_fraction: float = 0.2,
    test_fraction: float = 0.2,
) -> TimeSplit:
    total = train_fraction + validation_fraction + test_fraction
    if abs(total - 1.0) > 1e-9:
        raise ValueError("Split fractions must sum to 1.0")
    if len(df) < 10:
        raise ValueError("Not enough rows for time split")

    n = len(df)
    train_end = int(n * train_fraction)
    validation_end = train_end + int(n * validation_fraction)

    return TimeSplit(
        train=df.index[:train_end],
        validation=df.index[train_end:validation_end],
        test=df.index[validation_end:],
    )


def expanding_walk_forward_splits(
    df: pd.DataFrame,
    n_splits: int = 5,
    min_train_fraction: float = 0.5,
) -> list[tuple[pd.Index, pd.Index]]:
    if n_splits < 2:
        raise ValueError("n_splits must be at least 2")
    n = len(df)
    min_train = int(n * min_train_fraction)
    remaining = n - min_train
    if remaining < n_splits:
        return []

    fold_size = remaining // n_splits
    folds: list[tuple[pd.Index, pd.Index]] = []
    for i in range(n_splits):
        start = min_train + i * fold_size
        end = n if i == n_splits - 1 else start + fold_size
        folds.append((df.index[:start], df.index[start:end]))
    return folds


def nested_expanding_walk_forward_splits(
    df: pd.DataFrame,
    n_splits: int = 5,
    min_train_fraction: float = 0.5,
    tuning_fraction: float = 0.2,
) -> list[WalkForwardSplit]:
    if not 0.0 < tuning_fraction < 0.5:
        raise ValueError("tuning_fraction must be between 0.0 and 0.5")

    outer_folds = expanding_walk_forward_splits(df, n_splits, min_train_fraction)
    result: list[WalkForwardSplit] = []
    for fold_number, (train, evaluation) in enumerate(outer_folds, start=1):
        tuning_size = max(1, int(len(train) * tuning_fraction))
        development_size = len(train) - tuning_size
        if development_size < 10:
            raise ValueError("Not enough historical rows for nested tuning")
        result.append(
            WalkForwardSplit(
                fold=fold_number,
                train=train,
                tuning_train=train[:development_size],
                tuning_validation=train[development_size:],
                evaluation=evaluation,
            )
        )
    return result
