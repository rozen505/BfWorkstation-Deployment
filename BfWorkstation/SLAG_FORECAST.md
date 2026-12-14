# Прогноз шлака: запуск и API

Раздел существующего React: /slag-forecast. C# читает PostgreSQL, готовит входы,
ведёт перестройку и выбирает модель. Python обучает и обслуживает артефакты.

## Локальный запуск

Из корня BfWorkstation запустить подготовленный тестовый PostgreSQL:

~~~powershell
.\tools\start_mock_postgres.ps1
~~~

Модель, отдельный терминал:

~~~powershell
cd slag_prediction
$env:SLAG_MODEL_REGISTRY = "$PWD/.runtime/registry"
.\.venv\Scripts\python.exe -m uvicorn slag_prediction.api:app --app-dir src --host 127.0.0.1 --port 8000
~~~

Исходный артефакт должен быть в models/slag_residual_ridge_v3.joblib либо по SLAG_MODEL_PATH.
Для нового окружения: Python >=3.11, pip install -r requirements.txt.
Артефакты/данные/окружения исключены из Git.

C# Server, отдельный терминал из корня BfWorkstation:

~~~powershell
cd BfWorkstation/Server
$env:ConnectionStrings__Domceh = "Host=127.0.0.1;Port=55432;Database=nir_slag_test;Username=postgres;Pooling=true"
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:Kestrel__Endpoints__Http__Url = "http://127.0.0.1:5266"
dotnet run --no-launch-profile
~~~

Клиент, отдельный терминал из корня BfWorkstation:

~~~powershell
cd Client
npm ci
npm run dev
~~~

Umi выбирает 8001, если 8000 занят моделью. Адрес выводится в терминале:
http://localhost:8001/slag-forecast.
Для рабочей PostgreSQL заменить ConnectionStrings__Domceh. Просмотр и перестройка не записывают в исходные таблицы.

## Переносимая тестовая БД

Файл: ../outputs/slag_forecast/mock/nir_slag_test.dump, PostgreSQL custom format.
Восстановление только в новую пустую БД:

~~~powershell
createdb -h 127.0.0.1 -p 55432 -U postgres nir_slag_test
pg_restore -h 127.0.0.1 -p 55432 -U postgres -d nir_slag_test --no-owner --no-acl ../outputs/slag_forecast/mock/nir_slag_test.dump
~~~

Повторная сборка из оригиналов:

~~~powershell
slag_prediction/.venv/Scripts/python.exe slag_prediction/scripts/prepare_nb3_copy.py --backup PATH_TO_BACKUP.nb3 --out .local-db/import-v3
tools/import_mock_db.ps1 -SubsetExport PATH_TO_EXPORT.json
~~~

prepare_nb3_copy.py — утилита архива для разработки, не подготовка входов приложения.
start_mock_postgres.ps1 ожидает ZIP официальных PostgreSQL binaries в .local-db/postgresql.zip.
Обычный PostgreSQL также подходит. Импорт отказывается перезаписывать непустую БД.
Значения JSON не исполняются как SQL команды.

## C# API

- GET /api/slag-forecast/source — покрытие по печам.
- GET /api/slag-forecast/history?furnaceId=1&from=...&to=...&offset=0&count=25 — история; to исключён, count 1–100.
- GET /api/slag-forecast/models/1 — выбранная версия.
- POST /api/slag-forecast/rebuilds — очередь, ответ 202.
- GET /api/slag-forecast/rebuilds — последние задания.
- GET /api/slag-forecast/rebuilds/{id} — статус/метрики/журнал.
- GET /api/slag-forecast/rebuilds/{id}/events — SSE, Last-Event-ID и after.
- POST /api/slag-forecast/models/1/rollback — предыдущая версия.

~~~json
{
  "furnaceId": 1,
  "maxReleases": 2000,
  "activateIfAccepted": true,
  "recalculateInputs": false
}
~~~

false использует готовые SiPredictions; true вызывает существующий C# расчёт шихты в памяти.
Исходные таблицы не заменяются. Один активный процесс; второй POST возвращает 409.
Отсутствие свежей загрузки в течение часа приводит к пропуску выпуска при сыром пересчёте.

## Python API

Старые /health, /api/v1/slag/model, /api/v1/slag/predict и внутренний калькулятор сохранены.
Predict принимает необязательный model_version.

- POST /api/v1/slag/models/train: version, furnace_id, records(input + actual), feature_set; неизменяемый joblib.
- GET /api/v1/slag/models/{version}: метаданные, включая input_schema.
- Повторное обучение существующей версии возвращает 409.
- Обучение не меняет serving default. C# выбирает версии отдельно по печам.

v3 получает legacy_export_material_rows_v1, повторяющую старые колонки материалов.
Новые модели — turnover_totals_v1, суммы семи оборотов. Схемы нельзя смешивать.
Обучаемые преобразования внутри sklearn bundle остаются частью Python модели.

## Перестройка и ограничения

80% ранних пригодных выпусков train / 20% поздних validation; минимум 150 всего / 30 validation.
Средняя MAE должна улучшиться; деградация отдельной MAE/RMSE — не более 5% + 0.02 процентного пункта.
Пересечение validation со старым обучением либо неизвестная дата блокирует включение.
Финальный кандидат fit на полном снимке; показанные метрики относятся к модели на ранней части.

При ошибке/отклонении текущая версия сохраняется. Указатель версии записывается атомарно;
старые запросы продолжают использовать свою версию. Предыдущая доступна для отката.
Состояние: Server/.runtime/slag-forecast; реестр: SLAG_MODEL_REGISTRY. Папки доступны процессам на запись.
Один C# процесс владеет очередью. Незавершённые задания после перезапуска получают interrupted.
Закрытие вкладки не останавливает обучение. Клиент восстанавливает SSE и использует GET статуса при разрывах.
Проценты обозначают этапы, не точное время завершения.

История ретроспективная: шихта на конец выпуска, времени поступления лабораторных анализов нет.
Модель shadow. Данные старого обучения не доказывают качество на новых выпусках.
Расчёты имеют время, версию и fingerprint входов; пропуски не заменяются нулями.

JSON Charges покрывает 10–13 дней; сырой пересчёт дал 53 пригодных выпуска.
SQL экспорт обновлён до 100000 загрузок на печь, чтобы сохранить полное 30-дневное окно.
AvgFurnacesData отсутствует, три таблицы АСУ пусты; значения не синтезировались.
Это не мешает текущей модели, которая не использует АСУ.

## Проверки

~~~powershell
dotnet build BfWorkstation/ForecastChecks/ForecastChecks.csproj -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet BfWorkstation/ForecastChecks/bin/Debug/net8.0/ForecastChecks.dll
tools/check_forecast_api.ps1
~~~

~~~powershell
cd slag_prediction
.\.venv\Scripts\python.exe -m pytest tests/test_api.py tests/test_model_registry_api.py tests/test_production_model.py tests/test_feature_safety.py -q
~~~

Подробные результаты, скриншоты и ограничения tsc существующего клиента — WORK_LOG.md и ../outputs/slag_forecast.
