-- Выполняется в PostgreSQL / Navicat в БД domceh.
-- Постоянные таблицы только читаются. Вспомогательные объекты живут в pg_temp
-- до закрытия соединения. Итог: одно поле export_json, сохранить полностью в .json.
-- По умолчанию: печи 1,2; последние 30 суток ОТ ГОТОВЫХ SiPredictions КАЖДОЙ ПЕЧИ.
-- Настройки находятся в последнем WITH settings. Даты можно задать явно.
-- Ограничения применяются отдельно для каждой печи, без случайной выборки.

CREATE TEMP TABLE IF NOT EXISTS nir_export_session_marker (id integer);

CREATE OR REPLACE FUNCTION pg_temp.nir_export_table(
    table_name text, furnace_ids integer[], date_from timestamp,
    date_to timestamp, row_limit_per_furnace integer
) RETURNS jsonb LANGUAGE plpgsql AS $$
DECLARE
    relation regclass;
    furnace_column text;
    time_column text;
    column_schema jsonb;
    primary_key_columns jsonb;
    payload jsonb;
    export_sql text;
BEGIN
    IF table_name <> ALL (ARRAY['Charges', 'AvgFurnacesData', 'AsutpPredictions',
                               'AsutpPredictionV2s', 'AsutpPredictionV3s']) THEN
        RAISE EXCEPTION 'Unexpected table';
    END IF;
    IF row_limit_per_furnace < 1 OR row_limit_per_furnace > 100000 THEN
        RAISE EXCEPTION 'Limit must be between 1 and 100000';
    END IF;
    IF date_from IS NOT NULL AND date_to IS NOT NULL AND date_from >= date_to THEN
        RAISE EXCEPTION 'date_from must precede date_to';
    END IF;
    relation := to_regclass(format('public.%I', table_name));
    IF relation IS NULL THEN
        RETURN jsonb_build_object('name', table_name, 'status', 'missing');
    END IF;

    SELECT a.attname INTO furnace_column
    FROM pg_attribute a WHERE a.attrelid = relation AND a.attnum > 0 AND NOT a.attisdropped
      AND a.attname = ANY (ARRAY['FurnaceNumber','FurnanceNumber','FurnaceId','FurnaceID','FurnanceID'])
    ORDER BY array_position(ARRAY['FurnaceNumber','FurnanceNumber','FurnaceId','FurnaceID','FurnanceID'], a.attname) LIMIT 1;
    SELECT a.attname INTO time_column
    FROM pg_attribute a WHERE a.attrelid = relation AND a.attnum > 0 AND NOT a.attisdropped
      AND a.attname = ANY (ARRAY['Date','StartedAt','DateBeg'])
    ORDER BY array_position(ARRAY['Date','StartedAt','DateBeg'], a.attname) LIMIT 1;

    SELECT jsonb_agg(jsonb_build_object('name', a.attname,
               'type', format_type(a.atttypid, a.atttypmod),
               'not_null', a.attnotnull, 'identity', a.attidentity) ORDER BY a.attnum)
    INTO column_schema FROM pg_attribute a
    WHERE a.attrelid = relation AND a.attnum > 0 AND NOT a.attisdropped;
    SELECT coalesce(jsonb_agg(a.attname ORDER BY key.ordinality), '[]'::jsonb)
    INTO primary_key_columns FROM pg_index i
    CROSS JOIN LATERAL unnest(i.indkey) WITH ORDINALITY AS key(attnum, ordinality)
    JOIN pg_attribute a ON a.attrelid = i.indrelid AND a.attnum = key.attnum
    WHERE i.indrelid = relation AND i.indisprimary;

    IF furnace_column IS NULL OR time_column IS NULL THEN
        RETURN jsonb_build_object('name', table_name, 'status', 'unsupported_columns',
                                  'columns', column_schema);
    END IF;

    export_sql := format($query$
      WITH windows AS (
        SELECT "FurnaceId" AS furnace_id,
               coalesce($2, max("DateBeg")::timestamp - interval '30 days') AS date_from,
               coalesce($3, max("DateBeg")::timestamp + interval '1 day') AS date_to
        FROM public."SiPredictions" WHERE "FurnaceId" = ANY($1)
        GROUP BY "FurnaceId"
      ), ranked AS (
        SELECT t.*, row_number() OVER (
            PARTITION BY t.%1$I ORDER BY t.%2$I DESC, t.ctid DESC) AS __nir_export_rank
        FROM %3$s t JOIN windows w ON t.%1$I = w.furnace_id
        WHERE t.%2$I >= w.date_from AND t.%2$I < w.date_to
      ), selected AS (
        SELECT * FROM ranked WHERE __nir_export_rank <= $4
      )
      SELECT jsonb_build_object(
        'rows', coalesce((SELECT jsonb_agg(to_jsonb(s) - '__nir_export_rank'
                       ORDER BY s.%1$I, s.%2$I) FROM selected s), '[]'::jsonb),
        'row_count', (SELECT count(*) FROM selected),
        'counts', coalesce((SELECT jsonb_agg(c) FROM (
            SELECT r.%1$I AS furnace_id, count(*) AS matching_rows,
                   least(count(*), $4) AS exported_rows,
                   count(*) > $4 AS truncated
            FROM ranked r GROUP BY r.%1$I ORDER BY r.%1$I) c), '[]'::jsonb),
        'windows', coalesce((SELECT jsonb_agg(w ORDER BY w.furnace_id) FROM windows w), '[]'::jsonb)
      )
    $query$, furnace_column, time_column, relation);
    EXECUTE export_sql INTO payload USING furnace_ids, date_from, date_to, row_limit_per_furnace;
    RETURN jsonb_build_object('name', table_name, 'status', 'ok', 'columns', column_schema,
        'primary_key', primary_key_columns, 'furnace_column', furnace_column,
        'time_column', time_column, 'limit_per_furnace', row_limit_per_furnace) || payload;
END;
$$;

BEGIN TRANSACTION ISOLATION LEVEL REPEATABLE READ READ ONLY;

WITH settings AS (
    SELECT ARRAY[1,2]::integer[] AS furnace_ids,
           NULL::timestamp AS date_from, -- Пример: timestamp '2025-07-01 00:00:00'
           NULL::timestamp AS date_to,   -- Исключительная верхняя граница периода
           100000::integer AS charges_limit, -- Keep the complete 30-day burden history for raw recalculation.
           5000::integer AS process_limit,
           5000::integer AS prepared_process_limit
), requested_tables AS (
    SELECT 'Charges' AS name, charges_limit AS row_limit FROM settings
    UNION ALL SELECT 'AvgFurnacesData', process_limit FROM settings
    UNION ALL SELECT 'AsutpPredictions', prepared_process_limit FROM settings
    UNION ALL SELECT 'AsutpPredictionV2s', prepared_process_limit FROM settings
    UNION ALL SELECT 'AsutpPredictionV3s', prepared_process_limit FROM settings
)
SELECT jsonb_build_object(
    'format', 'nir-postgresql-subset-v1',
    'exported_at_utc', to_char(current_timestamp AT TIME ZONE 'UTC', 'YYYY-MM-DD"T"HH24:MI:SS"Z"'),
    'schema', 'public',
    'settings', (SELECT to_jsonb(s) FROM settings s),
    'tables', jsonb_agg(pg_temp.nir_export_table(t.name, s.furnace_ids,
                         s.date_from, s.date_to, t.row_limit) ORDER BY t.name)
) AS export_json
FROM requested_tables t CROSS JOIN settings s;

COMMIT;
