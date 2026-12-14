from __future__ import annotations

import copy
import math
import random
from dataclasses import asdict, dataclass

import numpy as np

try:
    import torch
    from torch import nn
except ImportError:  # pragma: no cover - exercised only without the optional dependency
    torch = None
    nn = None


@dataclass(frozen=True)
class GRUConfig:
    label: str
    lookback: int
    hidden_size: int
    learning_rate: float = 0.003
    weight_decay: float = 0.003
    batch_size: int = 64
    max_epochs: int = 250
    patience: int = 30
    min_epochs: int = 20
    seed: int = 42
    cell_type: str = "gru"

    def to_dict(self) -> dict[str, object]:
        return asdict(self)


@dataclass(frozen=True)
class RobustStandardizer:
    median: np.ndarray
    mean: np.ndarray
    std: np.ndarray

    @classmethod
    def fit(cls, values: np.ndarray) -> "RobustStandardizer":
        array = np.asarray(values, dtype=float)
        median = np.nanmedian(array, axis=0)
        median = np.where(np.isfinite(median), median, 0.0)
        filled = np.where(np.isfinite(array), array, median)
        mean = np.mean(filled, axis=0)
        std = np.std(filled, axis=0)
        std = np.where(np.isfinite(std) & (std > 1e-12), std, 1.0)
        return cls(median=median, mean=mean, std=std)

    def transform(self, values: np.ndarray) -> np.ndarray:
        array = np.asarray(values, dtype=float)
        filled = np.where(np.isfinite(array), array, self.median)
        return (filled - self.mean) / self.std

    def inverse_transform(self, values: np.ndarray) -> np.ndarray:
        return np.asarray(values, dtype=float) * self.std + self.mean


@dataclass
class GRUTuningResult:
    config: GRUConfig
    best_epoch: int
    validation_loss: float
    validation_positions: np.ndarray
    validation_prediction: np.ndarray
    parameter_count: int


@dataclass
class FittedResidualGRU:
    model: object
    config: GRUConfig
    feature_scaler: RobustStandardizer
    residual_scaler: RobustStandardizer
    correction_low: np.ndarray
    correction_high: np.ndarray
    target_low: np.ndarray
    target_high: np.ndarray
    fitted_epochs: int
    parameter_count: int

    def predict(
        self,
        feature_values: np.ndarray,
        end_positions: np.ndarray,
        baseline: np.ndarray,
    ) -> np.ndarray:
        _require_torch()
        sequences = build_sequences(feature_values, end_positions, self.config.lookback)
        scaled = self.feature_scaler.transform(sequences)
        self.model.eval()
        with torch.no_grad():
            tensor = torch.as_tensor(scaled, dtype=torch.float32)
            correction_scaled = self.model(tensor).cpu().numpy()
        correction = self.residual_scaler.inverse_transform(correction_scaled)
        correction = np.clip(correction, self.correction_low, self.correction_high)
        prediction = np.asarray(baseline, dtype=float) + correction
        return np.clip(prediction, self.target_low, self.target_high)


def default_gru_candidates() -> list[GRUConfig]:
    return [
        GRUConfig("gru_l4_h8", lookback=4, hidden_size=8, learning_rate=0.003),
        GRUConfig("gru_l8_h16", lookback=8, hidden_size=16, learning_rate=0.003),
        GRUConfig(
            "gru_l12_h16",
            lookback=12,
            hidden_size=16,
            learning_rate=0.002,
            weight_decay=0.005,
        ),
    ]


def default_lstm_candidates() -> list[GRUConfig]:
    return [
        GRUConfig(
            "lstm_l4_h8",
            lookback=4,
            hidden_size=8,
            learning_rate=0.003,
            cell_type="lstm",
        ),
        GRUConfig(
            "lstm_l8_h12",
            lookback=8,
            hidden_size=12,
            learning_rate=0.003,
            cell_type="lstm",
        ),
        GRUConfig(
            "lstm_l12_h12",
            lookback=12,
            hidden_size=12,
            learning_rate=0.002,
            weight_decay=0.005,
            cell_type="lstm",
        ),
    ]


def valid_sequence_positions(positions: np.ndarray, lookback: int) -> np.ndarray:
    values = np.asarray(positions, dtype=int)
    return values[values >= lookback - 1]


def build_sequences(
    feature_values: np.ndarray,
    end_positions: np.ndarray,
    lookback: int,
) -> np.ndarray:
    values = np.asarray(feature_values, dtype=float)
    positions = np.asarray(end_positions, dtype=int)
    if values.ndim != 2:
        raise ValueError("feature_values must be a two-dimensional matrix")
    if lookback < 1:
        raise ValueError("lookback must be positive")
    if len(positions) == 0:
        return np.empty((0, lookback, values.shape[1]), dtype=float)
    if positions.min() < lookback - 1 or positions.max() >= len(values):
        raise ValueError("Sequence positions must have a complete past-only window")
    return np.stack(
        [values[position - lookback + 1 : position + 1] for position in positions],
        axis=0,
    )


def tune_residual_gru(
    feature_values: np.ndarray,
    residual_values: np.ndarray,
    target_values: np.ndarray,
    baseline_values: np.ndarray,
    train_positions: np.ndarray,
    validation_positions: np.ndarray,
    config: GRUConfig,
) -> GRUTuningResult:
    _require_torch()
    train_end = valid_sequence_positions(train_positions, config.lookback)
    validation_end = valid_sequence_positions(validation_positions, config.lookback)
    if len(train_end) < 20 or len(validation_end) == 0:
        raise ValueError("Not enough rows for recurrent-model tuning")

    feature_scaler = RobustStandardizer.fit(feature_values[train_positions])
    residual_scaler = RobustStandardizer.fit(residual_values[train_end])
    train_x = feature_scaler.transform(
        build_sequences(feature_values, train_end, config.lookback)
    )
    validation_x = feature_scaler.transform(
        build_sequences(feature_values, validation_end, config.lookback)
    )
    train_y = residual_scaler.transform(residual_values[train_end])
    validation_y = residual_scaler.transform(residual_values[validation_end])

    model, best_epoch, validation_loss = _train_with_validation(
        train_x,
        train_y,
        validation_x,
        validation_y,
        config,
    )
    model.eval()
    with torch.no_grad():
        correction_scaled = model(
            torch.as_tensor(validation_x, dtype=torch.float32)
        ).cpu().numpy()
    correction = residual_scaler.inverse_transform(correction_scaled)
    correction_low, correction_high, target_low, target_high = _prediction_limits(
        residual_values[train_end], target_values[train_end]
    )
    correction = np.clip(correction, correction_low, correction_high)
    prediction = baseline_values[validation_end] + correction
    prediction = np.clip(prediction, target_low, target_high)
    return GRUTuningResult(
        config=config,
        best_epoch=best_epoch,
        validation_loss=validation_loss,
        validation_positions=validation_end,
        validation_prediction=prediction,
        parameter_count=_parameter_count(model),
    )


def fit_residual_gru(
    feature_values: np.ndarray,
    residual_values: np.ndarray,
    target_values: np.ndarray,
    train_positions: np.ndarray,
    config: GRUConfig,
    epochs: int,
) -> FittedResidualGRU:
    _require_torch()
    train_end = valid_sequence_positions(train_positions, config.lookback)
    if len(train_end) < 20:
        raise ValueError("Not enough rows to fit the recurrent model")
    # min_epochs constrains early stopping during tuning only.  The final fit
    # must honor the selected epoch even when validation peaked earlier.
    fitted_epochs = max(1, min(int(epochs), config.max_epochs))
    feature_scaler = RobustStandardizer.fit(feature_values[train_positions])
    residual_scaler = RobustStandardizer.fit(residual_values[train_end])
    train_x = feature_scaler.transform(
        build_sequences(feature_values, train_end, config.lookback)
    )
    train_y = residual_scaler.transform(residual_values[train_end])
    model = _train_fixed_epochs(train_x, train_y, config, fitted_epochs)
    correction_low, correction_high, target_low, target_high = _prediction_limits(
        residual_values[train_end], target_values[train_end]
    )
    return FittedResidualGRU(
        model=model,
        config=config,
        feature_scaler=feature_scaler,
        residual_scaler=residual_scaler,
        correction_low=correction_low,
        correction_high=correction_high,
        target_low=target_low,
        target_high=target_high,
        fitted_epochs=fitted_epochs,
        parameter_count=_parameter_count(model),
    )


if nn is not None:

    class ResidualRecurrentNetwork(nn.Module):
        def __init__(
            self,
            input_size: int,
            hidden_size: int,
            output_size: int,
            cell_type: str,
        ):
            super().__init__()
            if cell_type not in {"gru", "lstm"}:
                raise ValueError(f"Unsupported recurrent cell: {cell_type}")
            recurrent_class = nn.GRU if cell_type == "gru" else nn.LSTM
            self.recurrent = recurrent_class(
                input_size=input_size,
                hidden_size=hidden_size,
                num_layers=1,
                batch_first=True,
            )
            self.hidden_norm = nn.LayerNorm(hidden_size)
            self.recurrent_head = nn.Sequential(
                nn.Linear(hidden_size, hidden_size),
                nn.Tanh(),
                nn.Linear(hidden_size, output_size),
            )
            self.direct_head = nn.Linear(input_size, output_size)

        def forward(self, values: object) -> object:
            _, state = self.recurrent(values)
            hidden = state[0] if isinstance(state, tuple) else state
            recurrent = self.recurrent_head(self.hidden_norm(hidden[-1]))
            direct = self.direct_head(values[:, -1, :])
            return direct + recurrent

else:

    class ResidualRecurrentNetwork:  # pragma: no cover - import guard only
        pass


def _train_with_validation(
    train_x: np.ndarray,
    train_y: np.ndarray,
    validation_x: np.ndarray,
    validation_y: np.ndarray,
    config: GRUConfig,
) -> tuple[object, int, float]:
    _set_deterministic_seed(config.seed)
    model = ResidualRecurrentNetwork(
        input_size=train_x.shape[2],
        hidden_size=config.hidden_size,
        output_size=train_y.shape[1],
        cell_type=config.cell_type,
    )
    optimizer = torch.optim.AdamW(
        model.parameters(),
        lr=config.learning_rate,
        weight_decay=config.weight_decay,
    )
    loss_fn = nn.SmoothL1Loss(beta=1.0)
    train_x_tensor = torch.as_tensor(train_x, dtype=torch.float32)
    train_y_tensor = torch.as_tensor(train_y, dtype=torch.float32)
    validation_x_tensor = torch.as_tensor(validation_x, dtype=torch.float32)
    validation_y_tensor = torch.as_tensor(validation_y, dtype=torch.float32)
    generator = torch.Generator().manual_seed(config.seed)
    best_state = copy.deepcopy(model.state_dict())
    best_loss = math.inf
    best_epoch = 1
    stale_epochs = 0

    for epoch in range(1, config.max_epochs + 1):
        model.train()
        order = torch.randperm(len(train_x_tensor), generator=generator)
        for start in range(0, len(order), config.batch_size):
            batch = order[start : start + config.batch_size]
            optimizer.zero_grad(set_to_none=True)
            prediction = model(train_x_tensor[batch])
            loss = loss_fn(prediction, train_y_tensor[batch])
            loss.backward()
            nn.utils.clip_grad_norm_(model.parameters(), max_norm=1.0)
            optimizer.step()

        model.eval()
        with torch.no_grad():
            validation_loss = float(
                loss_fn(model(validation_x_tensor), validation_y_tensor).item()
            )
        if validation_loss < best_loss - 1e-5:
            best_loss = validation_loss
            best_epoch = epoch
            best_state = copy.deepcopy(model.state_dict())
            stale_epochs = 0
        else:
            stale_epochs += 1
        if epoch >= config.min_epochs and stale_epochs >= config.patience:
            break

    model.load_state_dict(best_state)
    return model, best_epoch, best_loss


def _train_fixed_epochs(
    train_x: np.ndarray,
    train_y: np.ndarray,
    config: GRUConfig,
    epochs: int,
) -> object:
    _set_deterministic_seed(config.seed)
    model = ResidualRecurrentNetwork(
        input_size=train_x.shape[2],
        hidden_size=config.hidden_size,
        output_size=train_y.shape[1],
        cell_type=config.cell_type,
    )
    optimizer = torch.optim.AdamW(
        model.parameters(),
        lr=config.learning_rate,
        weight_decay=config.weight_decay,
    )
    loss_fn = nn.SmoothL1Loss(beta=1.0)
    train_x_tensor = torch.as_tensor(train_x, dtype=torch.float32)
    train_y_tensor = torch.as_tensor(train_y, dtype=torch.float32)
    generator = torch.Generator().manual_seed(config.seed)
    for _ in range(epochs):
        model.train()
        order = torch.randperm(len(train_x_tensor), generator=generator)
        for start in range(0, len(order), config.batch_size):
            batch = order[start : start + config.batch_size]
            optimizer.zero_grad(set_to_none=True)
            prediction = model(train_x_tensor[batch])
            loss = loss_fn(prediction, train_y_tensor[batch])
            loss.backward()
            nn.utils.clip_grad_norm_(model.parameters(), max_norm=1.0)
            optimizer.step()
    return model


def _prediction_limits(
    residual: np.ndarray,
    target: np.ndarray,
) -> tuple[np.ndarray, np.ndarray, np.ndarray, np.ndarray]:
    return (
        np.nanquantile(residual, 0.01, axis=0),
        np.nanquantile(residual, 0.99, axis=0),
        np.nanquantile(target, 0.005, axis=0),
        np.nanquantile(target, 0.995, axis=0),
    )


def _parameter_count(model: object) -> int:
    return int(sum(parameter.numel() for parameter in model.parameters()))


def _set_deterministic_seed(seed: int) -> None:
    random.seed(seed)
    np.random.seed(seed)
    torch.manual_seed(seed)
    torch.set_num_threads(1)
    torch.use_deterministic_algorithms(True, warn_only=True)


def _require_torch() -> None:
    if torch is None or nn is None:
        raise RuntimeError(
            "PyTorch is required for recurrent experiments. Install the recurrent extra."
        )
