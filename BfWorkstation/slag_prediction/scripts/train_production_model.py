from __future__ import annotations

import argparse
import hashlib
import json
import sys
from pathlib import Path

import pandas as pd

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))

from slag_prediction.advanced_models import CandidateSpec
from slag_prediction.config import load_config
from slag_prediction.data_loader import read_dataset
from slag_prediction.production import fit_production_bundle
from slag_prediction.statistical_validation import paired_block_bootstrap


def main() -> None:
    parser = argparse.ArgumentParser(description="Train and save the accepted slag prediction model.")
    parser.add_argument("--data", required=True, help="Path to the training Excel or CSV dataset.")
    parser.add_argument("--predictions", required=True, help="Advanced walk-forward predictions CSV.")
    parser.add_argument("--out", default=str(ROOT / "models" / "slag_residual_ridge_v1.joblib"))
    parser.add_argument("--report-out", default=str(ROOT / "reports" / "production_model"))
    parser.add_argument("--config", default=None)
    args = parser.parse_args()

    config = load_config(args.config)
    data_path = Path(args.data)
    df = read_dataset(data_path)
    predictions = pd.read_csv(args.predictions)
    selected = predictions[
        (predictions["model"] == "residual_ridge")
        & (predictions["feature_set"] == "slag_burden_full")
    ].copy()
    if selected.empty:
        raise ValueError("Accepted candidate predictions are missing")

    q80 = {}
    q90 = {}
    for target in config.targets:
        error = (selected[f"prediction_{target}"] - selected[f"actual_{target}"]).abs()
        q80[target] = float(error.quantile(0.80))
        q90[target] = float(error.quantile(0.90))

    stability = paired_block_bootstrap(selected, config.targets)
    source_hash = hashlib.sha256(data_path.read_bytes()).hexdigest()
    bundle = fit_production_bundle(
        df,
        targets=config.targets,
        feature_set="slag_burden_full",
        spec=CandidateSpec("ridge", {"alpha": 1000.0}),
        error_q80=pd.Series(q80),
        error_q90=pd.Series(q90),
        delay_threshold_minutes=config.delay_threshold_minutes,
        shutdown_threshold_minutes=config.shutdown_threshold_minutes,
        metadata={
            "source_file": data_path.name,
            "source_sha256": source_hash,
            "validation_method": "5-fold nested expanding walk-forward",
            "production_gate": "passed on advanced model acceptance table",
        },
    )

    model_path = Path(args.out)
    model_path.parent.mkdir(parents=True, exist_ok=True)
    bundle.save(str(model_path))
    metadata_path = model_path.with_suffix(".metadata.json")
    metadata_path.write_text(json.dumps(bundle.metadata, ensure_ascii=False, indent=2), encoding="utf-8")

    report_dir = Path(args.report_out)
    report_dir.mkdir(parents=True, exist_ok=True)
    stability_path = report_dir / "block_bootstrap_stability.csv"
    stability.to_csv(stability_path, index=False, encoding="utf-8-sig")
    report_path = report_dir / "production_model_report.md"
    report_path.write_text(render_report(bundle, stability, q80, q90), encoding="utf-8")

    print(f"model: {model_path}")
    print(f"metadata: {metadata_path}")
    print(f"stability: {stability_path}")
    print(f"report: {report_path}")


def render_report(bundle, stability: pd.DataFrame, q80: dict[str, float], q90: dict[str, float]) -> str:
    mean_row = stability[stability["target"] == "mean"].iloc[0]
    mgo_row = stability[stability["target"] == "lab_MgO_1"].iloc[0]
    lines = [
        "# Отчёт по модели-кандидату",
        "",
        "## Решение",
        "",
        "Residual Ridge прошла внутренний приёмочный порог. Модель пригодна для shadow-режима, но пока не должна использоваться для автоматического управления печью. Для этого необходима проспективная проверка на новых выпусках.",
        "",
        "## Устройство модели",
        "",
        f"- Версия: `{bundle.version}`.",
        "- Основа: последний доступный анализ шлака.",
        "- Обучаемая часть: ограниченная поправка к последнему анализу.",
        "- Входы: прошлые анализы, интервалы, химия загрузки и её тренды.",
        "- АСУ ТП отключена, поскольку не прошла временную проверку.",
        f"- Обучающих строк: {bundle.metadata['training_rows']}.",
        f"- Период обучения: {bundle.metadata['training_start']} — {bundle.metadata['training_end']}.",
        "",
        "## Статистическая устойчивость",
        "",
        f"- Среднее улучшение MAE: {mean_row['observed_mae_improvement']:.4f} п.п.",
        f"- 95%-й интервал блочного bootstrap: [{mean_row['ci95_low']:.4f}; {mean_row['ci95_high']:.4f}].",
        f"- Вероятность общего улучшения по bootstrap: {mean_row['probability_of_improvement']:.3f}.",
        f"- Для MgO интервал: [{mgo_row['ci95_low']:.4f}; {mgo_row['ci95_high']:.4f}], поэтому отдельный эффект по MgO пока не доказан.",
        "",
        "## Эмпирические ошибки",
        "",
        "| Компонент | Ошибка в 80% случаев | Ошибка в 90% случаев |",
        "| --- | ---: | ---: |",
    ]
    for target in bundle.targets:
        lines.append(f"| {target} | {q80[target]:.4f} | {q90[target]:.4f} |")
    lines.extend(
        [
            "",
            "## Эксплуатационные ограничения",
            "",
            "- Прогноз ограничивается диапазонами, выученными на обучающих данных.",
            "- При более чем 20% пропусков или 25% признаков вне диапазона выставляется `caution`.",
            "- Первое применение допускается только в shadow-режиме рядом с лабораторными результатами.",
            "- После изменения материального баланса или схемы выгрузки требуется переобучение.",
            "- До управляющих решений необходима проспективная проверка на новых выпусках.",
            "",
        ]
    )
    return "\n".join(lines)


if __name__ == "__main__":
    main()
