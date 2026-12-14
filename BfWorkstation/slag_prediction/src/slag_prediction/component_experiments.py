from __future__ import annotations

import json
import warnings

import numpy as np
import pandas as pd
from sklearn.exceptions import ConvergenceWarning

from .component_models import ComponentSpec, SingleTargetResidualModel, build_component_estimator, component_specs
from .config import ProjectConfig
from .data_loader import safe_numeric_frame
from .experiments import markdown_table
from .feature_groups import add_derived_features
from .history_features import add_extended_history_features, history_feature_groups
from .metrics import regression_metrics
from .models import last_available_slag_prediction
from .physical_features import add_physical_features, candidate_feature_sets, prepare_feature_frame
from .validation import nested_expanding_walk_forward_splits


def run_component_experiment(
    df: pd.DataFrame,
    reference_predictions: pd.DataFrame,
    config: ProjectConfig,
) -> tuple[pd.DataFrame, pd.DataFrame, pd.DataFrame, pd.DataFrame]:
    enriched = add_extended_history_features(
        add_physical_features(
            add_derived_features(df, config.delay_threshold_minutes, config.shutdown_threshold_minutes)
        )
    )
    groups = history_feature_groups(enriched)
    base = candidate_feature_sets(enriched)["slag_burden_full"]
    feature_columns = {
        "v1": base,
        "v1_plus_central": base + groups["central"],
        "v1_plus_variability": base + groups["variability"],
    }
    prepared = {
        name: prepare_feature_frame(enriched, list(dict.fromkeys(columns)))
        for name, columns in feature_columns.items()
    }
    folds = nested_expanding_walk_forward_splits(
        enriched,
        n_splits=config.walk_forward.n_splits,
        min_train_fraction=config.walk_forward.min_train_fraction,
        tuning_fraction=config.walk_forward.tuning_fraction,
    )
    y = safe_numeric_frame(enriched, config.targets)
    reference = reference_predictions[
        (reference_predictions["model"] == "residual_ridge")
        & (reference_predictions["feature_set"] == "slag_burden_full")
    ].copy()
    reference["row_index"] = pd.to_numeric(reference["row_index"], errors="raise").astype(int)

    prediction_rows: list[dict[str, object]] = []
    selection_rows: list[dict[str, object]] = []
    specs_by_family = component_specs()
    for fold in folds:
        fallback = y.loc[fold.train].mean()
        baseline = last_available_slag_prediction(enriched, config.targets, fallback=fallback)
        fold_reference = reference[reference["fold"] == fold.fold].set_index("row_index")
        for target in config.targets:
            family_best: dict[str, tuple[float, str, ComponentSpec]] = {}
            for family, specs in specs_by_family.items():
                best = _select_component_candidate(
                    prepared,
                    enriched,
                    y[target],
                    baseline[target],
                    fold.tuning_train,
                    fold.tuning_validation,
                    specs,
                )
                family_best[family] = best

            baseline_score = _score(
                y.loc[fold.tuning_validation, target].to_numpy(),
                baseline.loc[fold.tuning_validation, target].to_numpy(),
            )
            composite_options = [(baseline_score, "last_available_slag", "", None)] + [
                (score, f"residual_{family}", feature_set, spec)
                for family, (score, feature_set, spec) in family_best.items()
            ]
            selected_score, selected_model, selected_set, selected_spec = min(
                composite_options, key=lambda item: item[0]
            )

            family_predictions: dict[str, np.ndarray] = {}
            for family, (score, feature_set, spec) in family_best.items():
                family_predictions[f"residual_{family}"] = _fit_component(
                    prepared[feature_set],
                    y[target],
                    baseline[target],
                    fold.train,
                    fold.evaluation,
                    spec,
                )
                selection_rows.append(
                    {
                        "fold": fold.fold,
                        "target": target,
                        "candidate": f"residual_{family}",
                        "selected_feature_set": feature_set,
                        "selected_spec": spec.label,
                        "tuning_score": score,
                    }
                )

            if selected_model == "last_available_slag":
                composite_prediction = baseline.loc[fold.evaluation, target].to_numpy()
            else:
                composite_prediction = family_predictions[selected_model]
            selection_rows.append(
                {
                    "fold": fold.fold,
                    "target": target,
                    "candidate": "component_composite",
                    "selected_feature_set": selected_set,
                    "selected_spec": selected_spec.label if selected_spec else "baseline",
                    "selected_model": selected_model,
                    "tuning_score": selected_score,
                }
            )

            for offset, row_index in enumerate(fold.evaluation):
                row: dict[str, object] = {
                    "row_index": int(row_index),
                    "DateBeg": str(enriched.loc[row_index, "DateBeg"]),
                    "fold": fold.fold,
                    "target": target,
                    "actual": float(y.loc[row_index, target]),
                    "last_available_slag": float(baseline.loc[row_index, target]),
                    "v1": float(fold_reference.loc[row_index, f"prediction_{target}"]),
                    "component_composite": float(composite_prediction[offset]),
                }
                for model_name, prediction in family_predictions.items():
                    row[model_name] = float(prediction[offset])
                prediction_rows.append(row)

    predictions = pd.DataFrame(prediction_rows)
    metrics = _metrics_from_predictions(predictions, config.targets)
    comparison = _comparison_vs_v1(metrics)
    selections = pd.DataFrame(selection_rows)
    return metrics, comparison, selections, predictions


def _select_component_candidate(
    prepared: dict[str, pd.DataFrame],
    df: pd.DataFrame,
    target: pd.Series,
    baseline: pd.Series,
    train_index: pd.Index,
    validation_index: pd.Index,
    specs: list[ComponentSpec],
) -> tuple[float, str, ComponentSpec]:
    residual = target.loc[train_index] - baseline.loc[train_index]
    base_x = prepared["v1"]
    best_spec: tuple[float, ComponentSpec] | None = None
    for spec in specs:
        try:
            prediction = _fit_for_validation(
                base_x, target, baseline, residual, train_index, validation_index, spec
            )
        except (ValueError, FloatingPointError):
            continue
        score = _score(target.loc[validation_index].to_numpy(), prediction)
        if best_spec is None or score < best_spec[0]:
            best_spec = (score, spec)
    if best_spec is None:
        raise RuntimeError(f"No valid component candidate for {specs[0].family}")
    _, selected_spec = best_spec

    best_features: tuple[float, str] | None = None
    for feature_set, x in prepared.items():
        try:
            prediction = _fit_for_validation(
                x, target, baseline, residual, train_index, validation_index, selected_spec
            )
        except (ValueError, FloatingPointError):
            continue
        score = _score(target.loc[validation_index].to_numpy(), prediction)
        if best_features is None or score < best_features[0]:
            best_features = (score, feature_set)
    if best_features is None:
        raise RuntimeError(f"No valid feature set for {selected_spec.family}")
    score, feature_set = best_features
    return score, feature_set, selected_spec


def _fit_for_validation(
    x: pd.DataFrame,
    target: pd.Series,
    baseline: pd.Series,
    residual: pd.Series,
    train_index: pd.Index,
    validation_index: pd.Index,
    spec: ComponentSpec,
) -> np.ndarray:
    with warnings.catch_warnings():
        warnings.simplefilter("ignore", category=ConvergenceWarning)
        model = SingleTargetResidualModel(build_component_estimator(spec), spec).fit(
            x.loc[train_index], residual, target.loc[train_index]
        )
        return model.predict(x.loc[validation_index], baseline.loc[validation_index])


def _fit_component(
    x: pd.DataFrame,
    target: pd.Series,
    baseline: pd.Series,
    train_index: pd.Index,
    evaluation_index: pd.Index,
    spec: ComponentSpec,
) -> np.ndarray:
    residual = target.loc[train_index] - baseline.loc[train_index]
    with warnings.catch_warnings():
        warnings.simplefilter("ignore", category=ConvergenceWarning)
        model = SingleTargetResidualModel(build_component_estimator(spec), spec).fit(
            x.loc[train_index], residual, target.loc[train_index]
        )
    return model.predict(x.loc[evaluation_index], baseline.loc[evaluation_index])


def _score(actual: np.ndarray, prediction: np.ndarray) -> float:
    error = np.asarray(prediction, dtype=float) - np.asarray(actual, dtype=float)
    return float(np.mean(np.abs(error)) + 0.25 * np.sqrt(np.mean(error**2)))


def _metrics_from_predictions(predictions: pd.DataFrame, targets: list[str]) -> pd.DataFrame:
    model_columns = [
        "last_available_slag",
        "v1",
        "residual_ridge",
        "residual_elastic_net",
        "residual_huber",
        "component_composite",
    ]
    rows = []
    for (fold, target), group in predictions.groupby(["fold", "target"], sort=True):
        actual = group["actual"].to_numpy(dtype=float)
        for model in model_columns:
            result = regression_metrics(actual.reshape(-1, 1), group[model].to_numpy().reshape(-1, 1), [target]).iloc[0]
            rows.append({"fold": fold, "target": target, "model": model, **result.to_dict()})
    metric_frame = pd.DataFrame(rows)
    mean_rows = []
    for (fold, model), group in metric_frame.groupby(["fold", "model"], sort=True):
        mean_rows.append(
            {
                "fold": fold,
                "target": "mean",
                "model": model,
                "mae": float(group["mae"].mean()),
                "rmse": float(group["rmse"].mean()),
                "r2": float(group["r2"].mean()),
                "n": int(group["n"].min()),
            }
        )
    return pd.concat([metric_frame, pd.DataFrame(mean_rows)], ignore_index=True)


def _comparison_vs_v1(metrics: pd.DataFrame) -> pd.DataFrame:
    reference = metrics[metrics["model"] == "v1"][["fold", "target", "mae", "rmse"]].rename(
        columns={"mae": "v1_mae", "rmse": "v1_rmse"}
    )
    joined = metrics.merge(reference, on=["fold", "target"], how="inner", validate="many_to_one")
    joined["mae_delta_vs_v1"] = joined["mae"] - joined["v1_mae"]
    rows = []
    for (model, target), group in joined.groupby(["model", "target"], sort=False):
        weights = group["n"].to_numpy(dtype=float)
        rmse = float(np.sqrt(np.average(group["rmse"] ** 2, weights=weights)))
        v1_rmse = float(np.sqrt(np.average(group["v1_rmse"] ** 2, weights=weights)))
        rows.append(
            {
                "model": model,
                "target": target,
                "folds": int(group["fold"].nunique()),
                "folds_won_mae": int((group["mae_delta_vs_v1"] < -1e-12).sum()),
                "weighted_mae": float(np.average(group["mae"], weights=weights)),
                "v1_weighted_mae": float(np.average(group["v1_mae"], weights=weights)),
                "mae_delta_vs_v1": float(np.average(group["mae_delta_vs_v1"], weights=weights)),
                "weighted_rmse": rmse,
                "v1_weighted_rmse": v1_rmse,
                "rmse_delta_vs_v1": rmse - v1_rmse,
                "last_fold_mae_delta": float(group.loc[group["fold"].idxmax(), "mae_delta_vs_v1"]),
            }
        )
    return pd.DataFrame(rows)


def render_component_summary(comparison: pd.DataFrame, selections: pd.DataFrame) -> str:
    mean = comparison[comparison["target"] == "mean"].sort_values("mae_delta_vs_v1")
    per_target = comparison[
        comparison["model"].isin(["component_composite", "v1", "last_available_slag"])
        & comparison["target"].ne("mean")
    ].sort_values(["target", "mae_delta_vs_v1"])
    columns = [
        "model",
        "target",
        "folds_won_mae",
        "folds",
        "weighted_mae",
        "v1_weighted_mae",
        "mae_delta_vs_v1",
        "weighted_rmse",
        "rmse_delta_vs_v1",
        "last_fold_mae_delta",
    ]
    chosen = selections[selections["candidate"] == "component_composite"]
    choice_counts = (
        chosen.groupby(["target", "selected_model"], dropna=False)
        .size()
        .rename("folds_selected")
        .reset_index()
    )
    return "\n".join(
        [
            "# Этап 3. Отдельные модели по компонентам",
            "",
            "Для каждого компонента семейство модели, набор признаков, регуляризация, residual-ограничение и winsorization выбираются только на внутренней tuning-части fold.",
            "",
            "## Общий результат",
            "",
            markdown_table(mean[columns]),
            "",
            "## Составная модель по компонентам",
            "",
            markdown_table(per_target[columns]),
            "",
            "## Какие модели выбирались внутри fold",
            "",
            markdown_table(choice_counts),
            "",
        ]
    )
