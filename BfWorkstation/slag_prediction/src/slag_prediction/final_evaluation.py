from __future__ import annotations

from pathlib import Path

import pandas as pd

from .experiments import markdown_table
from .statistical_validation import paired_block_bootstrap


def run_final_evaluation(
    report_dir: str | Path,
    targets: list[str],
) -> tuple[pd.DataFrame, pd.DataFrame, str]:
    root = Path(report_dir)
    tables = root / "tables"
    alignment = pd.read_csv(tables / "stage1_alignment_comparison.csv")
    history = pd.read_csv(tables / "stage2_history_comparison.csv")
    history_predictions = pd.read_csv(tables / "stage2_history_predictions.csv")
    component_comparison = pd.read_csv(tables / "stage3_component_comparison.csv")
    component_predictions = pd.read_csv(tables / "stage3_component_predictions.csv")
    regime_candidate = pd.read_csv(tables / "stage4_regime_feature_ablation.csv")
    regime_metrics = pd.read_csv(tables / "stage4_regime_metrics.csv")
    regime_rows = pd.read_csv(tables / "stage4_regime_rows.csv")
    rolling = pd.read_csv(tables / "stage5_window_comparison.csv")
    asutp = pd.read_csv(tables / "stage6_asutp_comparison.csv")
    interval_metrics = pd.read_csv(tables / "stage7_interval_metrics.csv")

    candidate_summary = collect_candidate_summary(
        alignment, history, component_comparison, regime_candidate, rolling, asutp
    )
    bootstrap_frames = []
    component_bootstrap = paired_block_bootstrap(component_bootstrap_frame(component_predictions, targets), targets)
    component_bootstrap.insert(0, "candidate", "component_composite")
    bootstrap_frames.append(component_bootstrap)
    for candidate in ["v1_plus_central", "v1_plus_variability"]:
        candidate_bootstrap = paired_block_bootstrap(
            history_bootstrap_frame(history_predictions, targets, candidate), targets
        )
        candidate_bootstrap.insert(0, "candidate", candidate)
        bootstrap_frames.append(candidate_bootstrap)
    bootstrap = pd.concat(bootstrap_frames, ignore_index=True)
    report = render_final_report(
        candidate_summary,
        history,
        history_predictions,
        component_comparison,
        component_predictions,
        regime_metrics,
        regime_rows,
        interval_metrics,
        bootstrap,
    )
    return candidate_summary, bootstrap, report


def component_bootstrap_frame(predictions: pd.DataFrame, targets: list[str]) -> pd.DataFrame:
    wide = predictions.pivot_table(
        index=["row_index", "DateBeg", "fold"],
        columns="target",
        values=["actual", "v1", "component_composite"],
        aggfunc="first",
    )
    result = wide.reset_index()[["row_index", "DateBeg", "fold"]].copy()
    for target in targets:
        result[f"actual_{target}"] = wide[("actual", target)].to_numpy()
        result[f"baseline_{target}"] = wide[("v1", target)].to_numpy()
        result[f"prediction_{target}"] = wide[("component_composite", target)].to_numpy()
    return result


def history_bootstrap_frame(
    predictions: pd.DataFrame,
    targets: list[str],
    candidate: str,
) -> pd.DataFrame:
    reference = predictions[predictions["feature_set"] == "v1"].set_index(["row_index", "fold"])
    selected = predictions[predictions["feature_set"] == candidate].copy()
    result = selected[["row_index", "DateBeg", "fold"]].copy()
    selected_index = pd.MultiIndex.from_frame(selected[["row_index", "fold"]])
    for target in targets:
        result[f"actual_{target}"] = selected[f"actual_{target}"].to_numpy()
        result[f"baseline_{target}"] = reference.loc[selected_index, f"prediction_{target}"].to_numpy()
        result[f"prediction_{target}"] = selected[f"prediction_{target}"].to_numpy()
    return result


def collect_candidate_summary(
    alignment: pd.DataFrame,
    history: pd.DataFrame,
    component: pd.DataFrame,
    regime: pd.DataFrame,
    rolling: pd.DataFrame,
    asutp: pd.DataFrame,
) -> pd.DataFrame:
    rows = []

    def add(
        stage: str,
        candidate: str,
        dataset: str,
        row: pd.Series,
        reference_mae_column: str,
        mae_delta_column: str,
        rmse_delta_column: str,
    ) -> None:
        rows.append(
            {
                "stage": stage,
                "candidate": candidate,
                "dataset": dataset,
                "weighted_mae": float(row["weighted_mae"]),
                "reference_weighted_mae": float(row[reference_mae_column]),
                "mae_delta": float(row[mae_delta_column]),
                "weighted_rmse": float(row["weighted_rmse"]),
                "rmse_delta": float(row[rmse_delta_column]),
                "folds_won_mae": int(row["folds_won_mae"]),
                "folds": int(row["folds"]),
                "last_fold_mae_delta": float(row["last_fold_mae_delta"]),
            }
        )

    alignment_mean = alignment[alignment["target"] == "mean"]
    add(
        "1_alignment",
        "nested_selected",
        "main",
        alignment_mean[alignment_mean["alignment"] == "nested_selected"].iloc[0],
        "v1_weighted_mae",
        "mae_delta_vs_v1",
        "rmse_delta_vs_v1",
    )
    best_alignment = alignment_mean[~alignment_mean["alignment"].isin(["current", "nested_selected"])].sort_values("mae_delta_vs_v1").iloc[0]
    add("1_alignment", str(best_alignment["alignment"]), "main", best_alignment, "v1_weighted_mae", "mae_delta_vs_v1", "rmse_delta_vs_v1")

    history_mean = history[history["target"] == "mean"]
    for feature_set in ["nested_selected", "v1_plus_central", "v1_plus_variability"]:
        row = history_mean[history_mean["feature_set"] == feature_set].iloc[0]
        add("2_history", feature_set, "main", row, "v1_weighted_mae", "mae_delta_vs_v1", "rmse_delta_vs_v1")

    component_mean = component[(component["target"] == "mean") & (component["model"] == "component_composite")].iloc[0]
    add("3_components", "component_composite", "main", component_mean, "v1_weighted_mae", "mae_delta_vs_v1", "rmse_delta_vs_v1")

    regime_row = regime.iloc[0]
    add("4_regimes", "ridge_plus_regime", "main", regime_row, "v1_weighted_mae", "mae_delta_vs_v1", "rmse_delta_vs_v1")

    rolling_row = rolling[(rolling["target"] == "mean") & (rolling["window_strategy"] == "nested_selected")].iloc[0]
    add("5_rolling", "nested_selected", "main", rolling_row, "expanding_weighted_mae", "mae_delta_vs_expanding", "rmse_delta_vs_expanding")

    asutp_row = asutp[(asutp["target"] == "mean") & (asutp["feature_set"] == "nested_selected")].iloc[0]
    add("6_asutp", "nested_selected", "asutp_subset", asutp_row, "base_weighted_mae", "mae_delta_vs_base", "rmse_delta_vs_base")
    result = pd.DataFrame(rows)
    result["preliminary_gate"] = (
        result["mae_delta"].lt(0)
        & result["rmse_delta"].le(0)
        & result["folds_won_mae"].ge(4)
        & result["last_fold_mae_delta"].lt(0)
    )
    return result.sort_values(["dataset", "mae_delta"])


def render_final_report(
    candidates: pd.DataFrame,
    history_comparison: pd.DataFrame,
    history_predictions: pd.DataFrame,
    component_comparison: pd.DataFrame,
    component_predictions: pd.DataFrame,
    regime_metrics: pd.DataFrame,
    regime_rows: pd.DataFrame,
    interval_metrics: pd.DataFrame,
    bootstrap: pd.DataFrame,
) -> str:
    bootstrap_means = bootstrap[bootstrap["target"] == "mean"].set_index("candidate")
    eligible = candidates[
        candidates["candidate"].isin(bootstrap_means.index)
        & candidates["preliminary_gate"]
    ].copy()
    eligible["bootstrap_ci95_low"] = eligible["candidate"].map(bootstrap_means["ci95_low"])
    eligible["statistically_confirmed"] = eligible["bootstrap_ci95_low"].gt(0)
    confirmed = eligible[eligible["statistically_confirmed"]].sort_values("weighted_mae")
    accepted = not confirmed.empty
    chosen_name = str(confirmed.iloc[0]["candidate"]) if accepted else "v1"

    if chosen_name.startswith("v1_plus_"):
        chosen_rows = history_comparison[history_comparison["feature_set"] == chosen_name]
        mean = chosen_rows[chosen_rows["target"] == "mean"].iloc[0]
        target_rows = chosen_rows[chosen_rows["target"] != "mean"].copy()
        chosen_predictions = history_predictions[history_predictions["feature_set"] == chosen_name].copy()
        reference_predictions = history_predictions[history_predictions["feature_set"] == "v1"].copy()
        fold_table = _history_fold_table(chosen_predictions, reference_predictions)
        regime_display = _history_regime_table(
            chosen_predictions, reference_predictions, regime_rows, chosen_name
        )
        mae_delta = "mae_delta_vs_v1"
        rmse_delta = "rmse_delta_vs_v1"
        reference_mae = "v1_weighted_mae"
    else:
        chosen_rows = component_comparison[component_comparison["model"] == "component_composite"]
        mean = chosen_rows[chosen_rows["target"] == "mean"].iloc[0]
        target_rows = chosen_rows[chosen_rows["target"] != "mean"].copy()
        fold_table = _component_fold_table(component_predictions)
        regime_display = regime_metrics[
            regime_metrics["target"].eq("mean")
            & regime_metrics["model"].isin(["v1", "component_composite"])
        ][["regime", "model", "mae", "rmse", "n"]]
        mae_delta = "mae_delta_vs_v1"
        rmse_delta = "rmse_delta_vs_v1"
        reference_mae = "v1_weighted_mae"
    bootstrap_mean = bootstrap_means.loc[chosen_name] if chosen_name in bootstrap_means.index else bootstrap_means.iloc[0]
    statistically_confirmed = bool(accepted and bootstrap_mean["ci95_low"] > 0)
    decision = (
        f"Найден устойчиво лучший кандидат: `{chosen_name}` проходит итоговый gate."
        if accepted
        else "Улучшение составной модели слишком мало или статистически нестабильно; текущая Residual Ridge v1 остаётся лучшим решением."
    )

    interval_display = interval_metrics[interval_metrics["regime"].isin(["all", "caution"])][
        ["regime", "target", "coverage80", "coverage90", "mean_width80", "mean_width90", "n"]
    ]
    lines = [
        "# Итоговый отчёт развития модели шлака",
        "",
        "## Однозначный вывод",
        "",
        decision,
        "",
        "## Итоговый gate",
        "",
        f"- Кандидат: `{chosen_name}`.",
        f"- Weighted MAE: {mean['weighted_mae']:.4f} против {mean[reference_mae]:.4f} у v1 (разница {mean[mae_delta]:.4f}).",
        f"- Weighted RMSE: {mean['weighted_rmse']:.4f}; разница с v1 {mean[rmse_delta]:.4f}.",
        f"- Выиграно fold: {int(mean['folds_won_mae'])} из {int(mean['folds'])}.",
        f"- Последний fold: разница MAE {mean['last_fold_mae_delta']:.4f}.",
        f"- Block-bootstrap 95% интервал улучшения: [{bootstrap_mean['ci95_low']:.4f}; {bootstrap_mean['ci95_high']:.4f}].",
        f"- Статистическое подтверждение: {'да' if statistically_confirmed else 'нет'}.",
        "",
        "## Все проверенные направления",
        "",
        markdown_table(candidates),
        "",
        "## Метрики по компонентам",
        "",
        markdown_table(target_rows[["target", "folds_won_mae", "weighted_mae", "v1_weighted_mae", "mae_delta_vs_v1", "weighted_rmse", "rmse_delta_vs_v1", "last_fold_mae_delta"]]),
        "",
        "## Результаты по fold",
        "",
        markdown_table(fold_table),
        "",
        "## Обычные и особые режимы",
        "",
        markdown_table(regime_display),
        "",
        "## Неопределённость",
        "",
        markdown_table(interval_display),
        "",
        "## Итоговый набор признаков кандидата",
        "",
        "- v1: три прошлых анализа, признаки доступности, интервалы, химия загрузки по семи окнам, статистики и основность загрузки.",
        f"- Итоговое дополнение `{chosen_name}`: средние двух и трёх последних доступных анализов для каждого компонента.",
        "- АСУ ТП, rolling window, режимные признаки в регрессии и изменённая привязка загрузки не включаются, поскольку не прошли gate.",
        "",
        "## Правила статуса caution",
        "",
        "`caution` выставляется после длительной остановки, при резком изменении загрузки, более чем 20% пропусков, более чем 25% признаков вне train-диапазона или отрицательном интервале. В ответе сохраняется список причин. Для caution используется расширенный 90%-й conformal-интервал.",
        "",
        "## Переобучение",
        "",
        "- Основная стратегия: expanding history.",
        "- Плановое переобучение: после каждых 200 новых выпусков или ежемесячно, если 200 выпусков накопились раньше.",
        "- Внеплановое: при двух последовательных rolling-периодах с ухудшением MAE более чем на 10%, PSI ключевых признаков выше 0.25, изменении материального баланса или схемы выгрузки.",
        "- Перед заменой production-модели новый кандидат повторно проходит все пять временных gate и проспективный shadow-период.",
        "",
        "## Ограничения данных",
        "",
        "В выгрузке доступны только три прошлых анализа, поэтому признаки окна 5 не создавались. АСУ ТП содержит средние по объёмным оборотам, но не сырые 30/60/120-минутные окна; min/max внутри окна, доля вне нормы и скачки недоступны. C#-подготовка не изменялась без подтверждённого эффекта.",
        "",
    ]
    return "\n".join(lines)


def _history_fold_table(candidate: pd.DataFrame, reference: pd.DataFrame) -> pd.DataFrame:
    rows = []
    for model, frame in [("v1", reference), (str(candidate["feature_set"].iloc[0]), candidate)]:
        for fold, group in frame.groupby("fold", sort=True):
            actual_columns = [column for column in group.columns if column.startswith("actual_lab_")]
            prediction_columns = [column.replace("actual_", "prediction_") for column in actual_columns]
            actual = group[actual_columns].to_numpy(dtype=float)
            prediction = group[prediction_columns].to_numpy(dtype=float)
            error = prediction - actual
            rows.append(
                {
                    "fold": fold,
                    "model": model,
                    "mae": float(abs(error).mean()),
                    "rmse": float(((error**2).mean(axis=0) ** 0.5).mean()),
                    "n_component_rows": int(error.size),
                }
            )
    return pd.DataFrame(rows)


def _component_fold_table(component_predictions: pd.DataFrame) -> pd.DataFrame:
    rows = []
    for fold in sorted(component_predictions["fold"].unique()):
        fold_data = component_predictions[component_predictions["fold"] == fold]
        for model in ["v1", "component_composite"]:
            errors = [
                (group[model] - group["actual"]).to_numpy(dtype=float)
                for _, group in fold_data.groupby("target", sort=False)
            ]
            rows.append(
                {
                    "fold": fold,
                    "model": model,
                    "mae": float(pd.Series([abs(error).mean() for error in errors]).mean()),
                    "rmse": float(pd.Series([(error**2).mean() ** 0.5 for error in errors]).mean()),
                    "n_component_rows": len(fold_data),
                }
            )
    return pd.DataFrame(rows)


def _history_regime_table(
    candidate: pd.DataFrame,
    reference: pd.DataFrame,
    regimes: pd.DataFrame,
    candidate_name: str,
) -> pd.DataFrame:
    keys = ["row_index", "fold"]
    actual_columns = [column for column in candidate.columns if column.startswith("actual_lab_")]
    prediction_columns = [column.replace("actual_", "prediction_") for column in actual_columns]
    candidate_frame = candidate[keys + actual_columns + prediction_columns].copy()
    reference_frame = reference[keys + prediction_columns].copy().rename(
        columns={column: f"v1_{column}" for column in prediction_columns}
    )
    merged = candidate_frame.merge(reference_frame, on=keys, validate="one_to_one").merge(
        regimes, on=keys, validate="one_to_one"
    )
    masks = {
        "all": pd.Series(True, index=merged.index),
        "normal": merged["is_caution"].eq(0),
        "caution": merged["is_caution"].eq(1),
        "large_burden_change": merged["is_large_burden_change"].eq(1),
        "negative_interval_data_error": merged["has_negative_interval"].eq(1),
    }
    rows = []
    for regime, mask in masks.items():
        subset = merged[mask]
        if subset.empty:
            continue
        actual = subset[actual_columns].to_numpy(dtype=float)
        for model in ["v1", candidate_name]:
            columns = (
                [f"v1_{column}" for column in prediction_columns]
                if model == "v1"
                else prediction_columns
            )
            error = subset[columns].to_numpy(dtype=float) - actual
            rows.append(
                {
                    "regime": regime,
                    "model": model,
                    "mae": float(abs(error).mean()),
                    "rmse": float(((error**2).mean(axis=0) ** 0.5).mean()),
                    "n": len(subset),
                }
            )
    return pd.DataFrame(rows)
