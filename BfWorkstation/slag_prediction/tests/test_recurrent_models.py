from __future__ import annotations

import numpy as np
import pytest

pytest.importorskip("torch")

from slag_prediction.recurrent_models import (
    GRUConfig,
    RobustStandardizer,
    build_sequences,
    default_lstm_candidates,
    fit_residual_gru,
    tune_residual_gru,
)


def test_build_sequences_uses_only_past_and_current_rows() -> None:
    values = np.arange(20, dtype=float).reshape(10, 2)

    sequences = build_sequences(values, np.array([3, 6]), lookback=3)

    np.testing.assert_array_equal(sequences[0], values[1:4])
    np.testing.assert_array_equal(sequences[1], values[4:7])


def test_standardizer_uses_fitted_statistics_and_handles_missing_values() -> None:
    train = np.array([[1.0, np.nan], [3.0, 10.0], [5.0, 14.0]])
    future = np.array([[100.0, np.nan]])

    scaler = RobustStandardizer.fit(train)
    transformed = scaler.transform(future)

    assert scaler.mean[0] == 3.0
    assert np.isfinite(transformed).all()
    assert transformed[0, 0] > 10.0


def test_residual_gru_smoke_fit_and_predict() -> None:
    rng = np.random.default_rng(42)
    rows = 64
    features = rng.normal(size=(rows, 5))
    baseline = np.column_stack(
        [np.full(rows, 40.0), np.full(rows, 10.0)]
    )
    residual = np.column_stack(
        [0.3 * features[:, 0] - 0.1 * features[:, 1], 0.2 * features[:, 2]]
    )
    target = baseline + residual
    config = GRUConfig(
        "test_gru",
        lookback=4,
        hidden_size=4,
        max_epochs=15,
        patience=5,
        min_epochs=5,
        batch_size=16,
    )

    tuning = tune_residual_gru(
        feature_values=features,
        residual_values=residual,
        target_values=target,
        baseline_values=baseline,
        train_positions=np.arange(0, 44),
        validation_positions=np.arange(44, 54),
        config=config,
    )
    model = fit_residual_gru(
        feature_values=features,
        residual_values=residual,
        target_values=target,
        train_positions=np.arange(0, 54),
        config=config,
        epochs=tuning.best_epoch,
    )
    prediction = model.predict(features, np.arange(54, 64), baseline[54:64])

    assert prediction.shape == (10, 2)
    assert np.isfinite(prediction).all()
    assert model.parameter_count > 0
    assert model.fitted_epochs == tuning.best_epoch


def test_final_fit_honors_epoch_selected_before_minimum_stopping_epoch() -> None:
    rng = np.random.default_rng(7)
    rows = 24
    features = rng.normal(size=(rows, 3))
    residual = rng.normal(scale=0.1, size=(rows, 2))
    target = np.column_stack([np.full(rows, 40.0), np.full(rows, 10.0)]) + residual
    config = GRUConfig(
        "early_best",
        lookback=3,
        hidden_size=4,
        max_epochs=30,
        min_epochs=20,
        batch_size=8,
    )

    model = fit_residual_gru(
        feature_values=features,
        residual_values=residual,
        target_values=target,
        train_positions=np.arange(rows),
        config=config,
        epochs=5,
    )

    assert model.fitted_epochs == 5


def test_compact_lstm_smoke_fit_and_predict() -> None:
    rng = np.random.default_rng(11)
    rows = 48
    features = rng.normal(size=(rows, 4))
    baseline = np.column_stack([np.full(rows, 40.0), np.full(rows, 10.0)])
    residual = np.column_stack(
        [0.2 * features[:, 0], -0.15 * features[:, 1] + 0.05 * features[:, 2]]
    )
    target = baseline + residual
    config = GRUConfig(
        "lstm_test",
        lookback=4,
        hidden_size=4,
        max_epochs=8,
        patience=3,
        min_epochs=3,
        batch_size=16,
        cell_type="lstm",
    )

    tuning = tune_residual_gru(
        feature_values=features,
        residual_values=residual,
        target_values=target,
        baseline_values=baseline,
        train_positions=np.arange(0, 32),
        validation_positions=np.arange(32, 40),
        config=config,
    )
    model = fit_residual_gru(
        feature_values=features,
        residual_values=residual,
        target_values=target,
        train_positions=np.arange(0, 40),
        config=config,
        epochs=tuning.best_epoch,
    )
    prediction = model.predict(features, np.arange(40, 48), baseline[40:48])

    assert prediction.shape == (8, 2)
    assert np.isfinite(prediction).all()
    assert model.config.cell_type == "lstm"
    assert {candidate.cell_type for candidate in default_lstm_candidates()} == {"lstm"}
