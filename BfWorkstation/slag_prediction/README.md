# Slag Prediction

Отдельный Python-проект для воспроизводимого исследования прогноза состава доменного шлака.

Инструкция по запуску API, всем входным параметрам и интеграции с .NET: [SLAG_PREDICTIONS_API.md](SLAG_PREDICTIONS_API.md).

Проект не заменяет существующий C#-алгоритм подготовки данных. На первом этапе он использует текущие Excel/CSV-выгрузки как источник признаков, проверяет их качество, исключает признаки с утечкой и честно сравнивает baseline-модели с моделями поверх групп признаков.

## Главная цель

Проверить, можно ли прогнозировать лабораторный состав шлака текущего выпуска:

- `lab_CaO_1`
- `lab_SiO2_1`
- `lab_Al2O3_1`
- `lab_MgO_1`

и понять, какие группы признаков реально добавляют информацию:

- предыдущие анализы шлака;
- интервалы между выпусками;
- рассчитанная химия загрузки;
- параметры АСУ ТП;
- будущие группы признаков по типам материалов.

## Текущая модель API v3

API по умолчанию использует `slag-residual-ridge-v3-expanded`. Она сохраняет архитектуру Residual Ridge и набор из 90 признаков, но переобучена на `1493` строках расширенной очищенной выборки первой печи. Во временной walk-forward проверке на `747` поздних выпусках получены `MAE = 0.6410` п.п. и средний по компонентам `RMSE = 0.8470` п.п. На тех же строках предыдущий сохраненный артефакт v2 дал `MAE = 0.8701` п.п.

V3 работает в теневом режиме. Предыдущий файл `slag_residual_ridge_v2.joblib` сохранен для воспроизводимости и быстрого отката.

## Предыдущая модель-кандидат v2

Версия `slag-residual-ridge-v2` прогнозирует поправку к последнему доступному лабораторному анализу. Она сохраняет признаки v1 и добавляет только средние двух и трёх последних доступных анализов для каждого компонента. Модель использует:

- три предыдущих анализа шлака и признаки их доступности;
- интервалы и признаки длительных остановок;
- рассчитанные `CaO`, `SiO2`, `Al2O3`, `MgO` загрузки по семи окнам;
- средние, разброс, тренд и основность загрузки.
- средние двух и трёх прошлых доступных анализов шлака.

Параметры АСУ ТП в версию `v2` не включены: на пяти будущих периодах они не дали устойчивого прироста. Изменённая временная привязка загрузки, rolling window, режимные признаки внутри регрессии, Huber и нейросеть также не прошли итоговый gate.

Внутренняя walk-forward оценка `v2` относительно `v1`:

- MAE: `0.5104` против `0.5172`;
- RMSE: `0.6948` против `0.7070`;
- выигрыш по MAE: 5 из 5 временных блоков;
- улучшение общей MAE по блочному bootstrap: 95% интервал `[0.0030; 0.0121]` п.п.

V1 сохранена как контрольная точка. V2 предназначена для shadow-режима, но не для автоматического управления печью без проспективной проверки на новых выпусках.

## Проверка на очищенной выборке и рекуррентные модели

Для зафиксированной выборки из `1138` строк реализовано единое сравнение Ridge V2.0, residual-GRU и компактной residual-LSTM. Обе рекуррентные модели получают последовательность из `4`, `8` или `12` выпусков, прогнозируют поправку к последнему доступному анализу шлака и настраиваются только на внутреннем временном блоке каждого обучающего фолда.

На `569` вневыборочных строках пяти расширяющихся временных фолдов получены следующие средние результаты:

- Ridge V2.0: MAE `0.4803`, RMSE `0.6437`;
- residual-GRU: MAE `0.5024`, RMSE `0.6593`;
- residual-LSTM: MAE `0.5121`, RMSE `0.6717`.

Ridge выиграла у обеих рекуррентных моделей во всех пяти фолдах. Поэтому GRU и LSTM сохранены как воспроизводимые исследовательские реализации, но не заменяют Ridge V2.0 в текущем production-контуре.

Для запуска требуются зависимости из `requirements-recurrent.txt`:

```powershell
.venv\Scripts\python.exe -m pip install -r requirements-recurrent.txt
.venv\Scripts\python.exe scripts\run_cleaned_model_comparison.py `
  --data "C:\path\to\prediction.xlsx" `
  --out reports\cleaned_model_comparison
```

Скрипт сохраняет общие и пофолдовые метрики, подбор Ridge/GRU/LSTM, попарные прогнозы и блочный bootstrap. Маска `1138` строк является ретроспективной: перед производственной проверкой пороги очистки должны оцениваться только на прошлом обучающем периоде.

## Межпечное сравнение

Отдельный сценарий сравнивает две выгрузки с одинаковой схемой без изменения существующей подготовки признаков. Он проверяет локальную Ridge для каждой печи, прямой перенос модели между печами, объединённое обучение с признаком печи и текущую сохранённую Ridge V2 на данных второй печи. В объединённом эксперименте в обучение попадают только наблюдения обеих печей, доступные до начала соответствующего проверочного блока.

```powershell
.venv\Scripts\python.exe scripts\run_cross_furnace_study.py `
  --furnace-1 "C:\path\to\furnace_1.csv" `
  --furnace-2 "C:\path\to\furnace_2.csv" `
  --date-from "2025-04-01" `
  --out reports\cross_furnace_study
```

Параметры `--date-from` и `--date-to` задают общий календарный интервал для обеих печей. Сценарий сохраняет построчные вневыборочные прогнозы, метрики переноса, оценку дрейфа признаков и отдельную экспериментальную Ridge для второй печи. Эта модель не заменяет производственную версию автоматически.

## Методологические правила

1. Временной процесс проверяется только временным разбиением.
2. Случайный `KFold` для основной оценки не используется.
3. Все преобразования обучаются только на train-части.
4. Текущий лабораторный состав шлака не используется как вход.
5. `sum_major` и `sum_minor` запрещены по умолчанию, потому что в текущей выгрузке считаются из текущего шлака.
6. Текущий `Si` запрещен по умолчанию, пока не доказано, что он известен в момент прогноза.
7. C#-подготовка данных меняется только после отдельного обоснования и проверки.

## Этапы работ

### Этап 1. Скелет и аудит данных

Что делается:

- загрузка Excel/CSV;
- нормализация `DateBeg`;
- проверка строк, колонок, дублей, пропусков, диапазонов;
- проверка подозрительных интервалов;
- проверка leakage-кандидатов;
- формирование `data_quality_report.md` и таблиц.

Зачем:

- понять, можно ли доверять датасету для моделирования;
- отделить реальные признаки от полей, появляющихся после текущего выпуска;
- зафиксировать проблемы до обучения моделей.

### Этап 2. Baseline-модели

Что делается:

- train/validation/test по времени `60/20/20`;
- baseline среднего train;
- baseline последнего доступного анализа шлака;
- baseline среднего трех предыдущих анализов.

Зачем:

- модель имеет смысл только если превосходит простой прогноз по прошлому шлаку;
- R2 без MAE/RMSE и baseline может быть вводящим в заблуждение.

### Этап 3. Первые ablation-эксперименты

Что делается:

- `slag_history`;
- `burden_only`;
- `slag_history_plus_burden`;
- Ridge с подбором `alpha` на validation.

Зачем:

- ответить на первый главный вопрос: дает ли расчетная загрузка прирост относительно предыдущего шлака.

### Этап 4. Расширение признаков

Что делается после подтверждения методики:

- добавление АСУ ТП;
- проверка разных окон оборота;
- разделение загрузки по типам материалов;
- признаки остановок и больших интервалов;
- прошлые суммы состава, но не текущие.

Зачем:

- искать физически осмысленный прирост, а не улучшение за счет утечек.

### Этап 5. Расширение моделей

Что делается:

- ElasticNet;
- PLS;
- HistGradientBoosting / CatBoost / LightGBM;
- опционально нейронная сеть, если объем и качество данных это оправдают.

Зачем:

- проверить нелинейности и мультиколлинеарность после честного baseline.

### Этап 6. Анализ ошибок и производственная пригодность

Что делается:

- графики факт/прогноз;
- ошибка во времени;
- ошибка после остановок;
- ошибка по диапазонам targets;
- drift по месяцам/блокам;
- финальный список доступных признаков и утечек.

Зачем:

- понять, можно ли применять модель в реальном прогнозировании, а не только получить красивую метрику.

## Последовательная проверка во времени

Основной запуск дополнительно строит пять расширяющихся временных окон. В каждом окне:

- вся обучающая история находится раньше проверочного блока;
- параметр Ridge выбирается на внутреннем конце обучающей истории;
- после выбора модель переобучается на всей доступной истории;
- будущий блок используется только один раз для оценки;
- результат сравнивается с последним доступным анализом шлака.

В `walk_forward_comparison.csv` отрицательная `mae_delta_vs_last` означает улучшение относительно последнего доступного шлака. Для устойчивого кандидата ожидается не только отрицательная средняя разница, но и победа в большинстве временных окон.

## Быстрый запуск локально

Из папки `BfWorkstation/slag_prediction`:

```powershell
python scripts/run_audit.py --data "C:\path\to\prediction.xlsx"
python scripts/run_experiments.py --data "C:\path\to\prediction.xlsx"
```

Расширенный отбор моделей:

```powershell
.venv\Scripts\python.exe scripts/run_advanced_models.py --data "C:\path\to\prediction.xlsx" --out reports\advanced
```

Прогноз сохранённой моделью:

```powershell
.venv\Scripts\python.exe scripts\predict.py `
  --model models\slag_residual_ridge_v2.joblib `
  --data "C:\path\to\prediction.xlsx" `
  --out reports\predictions.xlsx
```

Результат содержит baseline, прогноз, величину поправки, адаптивные 80%-й и 90%-й conformal-интервалы, `prediction_status` (`normal`/`caution`) и `caution_reasons`. Строки `caution` нельзя использовать без ручной проверки.

Обучение принятой v2:

```powershell
.venv\Scripts\python.exe scripts\train_v2_model.py `
  --data "C:\path\to\prediction.xlsx" `
  --history-predictions reports\model_development_v2\tables\stage2_history_predictions.csv `
  --calibration reports\model_development_v2\tables\stage7_final_calibration.csv
```

Независимая проверка joblib, отчётов и сохранённого Excel:

```powershell
.venv\Scripts\python.exe scripts\validate_v2.py `
  --model models\slag_residual_ridge_v2.joblib `
  --data "C:\path\to\prediction.xlsx" `
  --predictions reports\model_development_v2\v2_smoke_predictions.xlsx `
  --report-dir reports\model_development_v2
```

Если используется bundled Python Codex:

```powershell
C:\Users\Евгений\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe scripts/run_audit.py --data "C:\path\to\prediction.xlsx"
C:\Users\Евгений\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe scripts/run_experiments.py --data "C:\path\to\prediction.xlsx"
```

Проверка сохранённых временных метрик независимым пересчётом:

```powershell
python scripts/validate_reports.py reports/prediction_main reports/prediction_asutp
```

## Docker

Запуск API и встроенного веб-интерфейса:

```powershell
docker compose up --build -d
```

После запуска веб-интерфейс доступен по адресу `http://localhost:8000/`, Swagger — по адресу `http://localhost:8000/docs`.

Исследовательский скрипт также можно выполнить в контейнере, явно указав Python:

```powershell
docker build -t slag-prediction .
docker run --rm -v "C:\path\to\data:/data" -v "${PWD}\reports:/app/reports" slag-prediction python scripts/run_experiments.py --data /data/prediction.xlsx
```

## Основные выходные файлы

- `reports/validation_hardening_summary.md`
- `reports/data_quality_report.md`
- `reports/tables/data_quality_summary.csv`
- `reports/tables/column_dictionary.csv`
- `reports/experiment_summary.md`
- `reports/tables/baseline_metrics.csv`
- `reports/tables/ridge_ablation_metrics.csv`
- `reports/tables/walk_forward_metrics.csv`
- `reports/tables/walk_forward_comparison.csv`
- `reports/tables/last_fold_drift.csv`
- `reports/prediction_1200_20260629_000802/advanced_model_summary.md`
- `reports/production_model/production_model_report.md`
- `reports/model_development_v2/FINAL_MODEL_DEVELOPMENT_REPORT.md`
- `reports/model_development_v2/tables/stage8_all_candidates.csv`
- `models/slag_residual_ridge_v2.joblib`
- `models/slag_residual_ridge_v2.metadata.json`
