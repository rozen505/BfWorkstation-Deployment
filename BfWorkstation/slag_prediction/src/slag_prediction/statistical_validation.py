from __future__ import annotations

import numpy as np
import pandas as pd


def paired_block_bootstrap(
    predictions: pd.DataFrame,
    targets: list[str],
    block_size: int = 20,
    n_resamples: int = 4000,
    random_state: int = 42,
) -> pd.DataFrame:
    rng = np.random.default_rng(random_state)
    differences: dict[str, list[np.ndarray]] = {target: [] for target in targets}
    differences["mean"] = []

    for _, fold in predictions.sort_values(["fold", "DateBeg"]).groupby("fold", sort=True):
        per_target = []
        for target in targets:
            actual = fold[f"actual_{target}"].to_numpy(dtype=float)
            baseline = fold[f"baseline_{target}"].to_numpy(dtype=float)
            candidate = fold[f"prediction_{target}"].to_numpy(dtype=float)
            improvement = np.abs(baseline - actual) - np.abs(candidate - actual)
            differences[target].append(improvement)
            per_target.append(improvement)
        differences["mean"].append(np.mean(np.column_stack(per_target), axis=1))

    rows = []
    for target, fold_arrays in differences.items():
        observed = float(np.mean(np.concatenate(fold_arrays)))
        samples = np.empty(n_resamples, dtype=float)
        for sample_index in range(n_resamples):
            sampled_parts = [_resample_blocks(values, block_size, rng) for values in fold_arrays]
            samples[sample_index] = float(np.mean(np.concatenate(sampled_parts)))
        rows.append(
            {
                "target": target,
                "observed_mae_improvement": observed,
                "ci95_low": float(np.quantile(samples, 0.025)),
                "ci95_high": float(np.quantile(samples, 0.975)),
                "probability_of_improvement": float(np.mean(samples > 0)),
                "n": int(sum(len(values) for values in fold_arrays)),
                "block_size": block_size,
                "n_resamples": n_resamples,
            }
        )
    return pd.DataFrame(rows)


def _resample_blocks(values: np.ndarray, block_size: int, rng: np.random.Generator) -> np.ndarray:
    n = len(values)
    size = min(block_size, n)
    starts = np.arange(max(1, n - size + 1))
    pieces = []
    collected = 0
    while collected < n:
        start = int(rng.choice(starts))
        block = values[start : start + size]
        pieces.append(block)
        collected += len(block)
    return np.concatenate(pieces)[:n]
