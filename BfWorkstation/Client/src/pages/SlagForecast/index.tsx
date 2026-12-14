import { useEffect, useRef, useState } from 'react';
import { history as navigation, useLocation } from '@umijs/max';
import { Alert, Button, Card, DatePicker, Descriptions, Drawer, Empty, Form, Grid, InputNumber, Progress,
  Select, Space, Spin, Statistic, Switch, Table, Tag, Typography } from 'antd';
import dayjs, { Dayjs } from 'dayjs';
import { ReloadOutlined, ExperimentOutlined } from '@ant-design/icons';
import LayoutDefault from '@/layouts/LayoutDefault';
import { api, base, Furnace, HistoryResult, Job, Model, Oxide, oxides, post, ProgressEvent, Rebuild, Release, Source } from '@/services/slagForecast';
import './index.less';

const { Title, Text, Paragraph } = Typography;
const number = (value: number | null | undefined) => value == null ? '—' : value.toFixed(2);
const time = (value: string | null | undefined) => value ? dayjs(value).format('DD.MM.YYYY HH:mm') : '—';
const terminal = (job: Job) => !['queued', 'running'].includes(job.status);
const statusName: Record<string, string> = {
  queued: 'В очереди', running: 'Выполняется', completed: 'Завершено', failed: 'Ошибка', interrupted: 'Прервано',
};

function CompositionChart({ rows, oxide }: { rows: Release[]; oxide: Oxide }) {
  const screens = Grid.useBreakpoint();
  const width = screens.md ? 900 : 600;
  const sorted = [...rows].sort((a, b) => a.dateBeg.localeCompare(b.dateBeg));
  const values = sorted.flatMap(row => [row.actual[oxide], row.prediction?.components[oxide].prediction])
    .filter((x): x is number => x != null && Number.isFinite(x));
  if (!values.length) return <Empty description="За выбранный период нет значений компонента" />;
  const min = Math.min(...values), max = Math.max(...values), padding = Math.max((max - min) * .15, .3);
  const lower = Math.max(0, min - padding), upper = max + padding;
  const firstTime = dayjs(sorted[0].dateBeg).valueOf(), lastTime = dayjs(sorted[sorted.length - 1].dateBeg).valueOf();
  const x = (index: number) => 76 + (dayjs(sorted[index].dateBeg).valueOf() - firstTime) * (width - 114) / Math.max(lastTime - firstTime, 1);
  const y = (value: number) => 240 - (value - lower) * 200 / (upper - lower);
  const path = (value: (row: Release) => number | null | undefined) => {
    let connected = false;
    return sorted.map((row, index) => {
      const current = value(row);
      if (current == null) { connected = false; return ''; }
      const point = (connected ? 'L' : 'M') + x(index) + ',' + y(current);
      connected = true; return point;
    }).join(' ');
  };
  return <div>
    <div className="chart-legend"><span className="actual-dot" /> Лабораторный анализ <span className="forecast-dot" /> Расчёт модели</div>
    <svg viewBox={'0 0 ' + width + ' 285'} style={{ fontSize: screens.md ? 12 : 20 }} role="img" aria-label={oxide + ': лабораторный состав и расчёт модели на текущей странице'} className="composition-chart">
      {[0, 1, 2, 3, 4].map(i => {
        const value = lower + (upper - lower) * i / 4;
        return <g key={i}><line x1="76" x2={width - 38} y1={y(value)} y2={y(value)} stroke="#e6eaf0" />
          <text x="68" y={y(value) + 4} textAnchor="end">{value.toFixed(1)}%</text></g>;
      })}
      <path d={path(row => row.actual[oxide])} stroke="#53657e" strokeWidth="2" fill="none" />
      <path d={path(row => row.prediction?.components[oxide].prediction)} stroke="#1677ff" strokeWidth="2.5" fill="none" />
      {sorted.map((row, i) => <g key={row.dateBeg}>
        {row.actual[oxide] != null && <circle cx={x(i)} cy={y(row.actual[oxide]!)} r="3" fill="#53657e" />}
        {row.prediction && <circle cx={x(i)} cy={y(row.prediction.components[oxide].prediction)} r="3" fill="#1677ff" />}
      </g>)}
      <text x="76" y="270">{dayjs(sorted[0].dateBeg).format(screens.md ? 'DD.MM.YYYY HH:mm' : 'DD.MM HH:mm')}</text>
      <text x={width - 38} y="270" textAnchor="end">{dayjs(sorted[sorted.length - 1].dateBeg).format(screens.md ? 'DD.MM.YYYY HH:mm' : 'DD.MM HH:mm')}</text>
    </svg>
    <Text type="secondary">Показана текущая страница. Пропуски не соединяются; масштаб оси Y зависит от значений.</Text>
  </div>;
}

export default function SlagForecast() {
  const location = useLocation();
  const query = new URLSearchParams(location.search);
  const furnaceId = Number(query.get('furnace') || 1);
  const page = Math.max(1, Number(query.get('page') || 1));
  const from = query.get('from') || '', to = query.get('to') || '';
  const [source, setSource] = useState<Source>();
  const [result, setResult] = useState<HistoryResult>();
  const [model, setModel] = useState<Model>();
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string>();
  const [oxide, setOxide] = useState<Oxide>('CaO');
  const [detail, setDetail] = useState<Release>();
  const [panel, setPanel] = useState(false);
  const [job, setJob] = useState<Job>();
  const [jobs, setJobs] = useState<Job[]>([]);
  const [events, setEvents] = useState<ProgressEvent[]>([]);
  const [streamState, setStreamState] = useState('Соединение');
  const [starting, setStarting] = useState(false);
  const [refresh, setRefresh] = useState(0);
  const [form] = Form.useForm();
  const completedJob = useRef<string>();

  function navigate(changes: Record<string, string | number>) {
    const params = new URLSearchParams(location.search);
    Object.entries(changes).forEach(([key, value]) => value === '' ? params.delete(key) : params.set(key, String(value)));
    navigation.replace({ pathname: '/slag-forecast', search: '?' + params.toString() });
  }

  useEffect(() => { api<Source>('/source').then(setSource).catch(ex => setError(ex.message)); }, []);
  useEffect(() => {
    let alive = true;
    setLoading(true); setError(undefined);
    const params = new URLSearchParams({ furnaceId: String(furnaceId), offset: String((page - 1) * 25), count: '25' });
    if (from) params.set('from', from);
    if (to) params.set('to', to);
    api<HistoryResult>('/history?' + params).then(value => { if (alive) setResult(value); })
      .catch(ex => { if (alive) setError(ex.message); }).finally(() => { if (alive) setLoading(false); });
    setModel(undefined);
    api<Model>('/models/' + furnaceId).then(value => { if (alive) setModel(value); }).catch(() => {});
    return () => { alive = false; };
  }, [furnaceId, page, from, to, refresh]);

  useEffect(() => {
    api<Job[]>('/rebuilds').then(value => {
      setJobs(value);
      const saved = localStorage.getItem('slag-rebuild-job');
      const selected = value.find(item => item.id === saved) || value.find(item => !terminal(item));
      if (selected) { setJob(selected); setEvents(selected.events); }
    }).catch(() => {});
  }, []);

  useEffect(() => {
    if (!job || terminal(job)) return;
    const id = job.id;
    let alive = true;
    let last = job.events.at(-1)?.id || 0;
    const stream = new EventSource(base + '/rebuilds/' + id + '/events?after=' + last);
    let fallback: ReturnType<typeof setTimeout> | undefined;
    const update = (value: Job) => {
      if (!alive) return;
      setJob(value); setEvents(value.events);
      setJobs(previous => [value, ...previous.filter(item => item.id !== id)]);
      if (terminal(value)) {
        stream.close(); setStreamState('Задание завершено');
        if (completedJob.current !== id) { completedJob.current = id; setRefresh(value => value + 1); }
      }
    };
    stream.onopen = () => { setStreamState('Прямое соединение'); if (fallback) clearTimeout(fallback); fallback = undefined; };
    stream.addEventListener('progress', message => {
      const value = JSON.parse((message as MessageEvent).data) as ProgressEvent;
      if (value.id <= last) return;
      last = value.id;
      setEvents(previous => [...previous.filter(item => item.id < value.id), value]);
      setJob(previous => previous && ({ ...previous, progress: value.progress, stage: value.stage,
        status: value.stage === 'queued' ? 'queued' : 'running' }));
    });
    stream.addEventListener('done', message => update(JSON.parse((message as MessageEvent).data)));
    const recover = async () => {
      fallback = undefined;
      try { const current = await api<Job>('/rebuilds/' + id); update(current); if (terminal(current)) return; } catch {}
      if (alive) fallback = setTimeout(recover, 10000);
    };
    stream.onerror = () => {
      setStreamState('Восстановление соединения; проверяем статус');
      if (!fallback) fallback = setTimeout(recover, 10000);
    };
    return () => { alive = false; stream.close(); if (fallback) clearTimeout(fallback); };
    // A job keeps its connection throughout progress updates.
  }, [job?.id, job ? terminal(job) : true]);

  async function start(values: any) {
    setStarting(true);
    try {
      const range: [Dayjs, Dayjs] | undefined = values.period;
      const request: Rebuild = {
        furnaceId, maxReleases: values.maxReleases, activateIfAccepted: values.activateIfAccepted,
        recalculateInputs: values.recalculateInputs,
        from: range?.[0].startOf('day').format('YYYY-MM-DDTHH:mm:ss'),
        to: range?.[1].add(1, 'day').startOf('day').format('YYYY-MM-DDTHH:mm:ss'),
      };
      const next = await post<Job>('/rebuilds', request);
      setJob(next); setEvents(next.events); localStorage.setItem('slag-rebuild-job', next.id);
      setJobs(previous => [next, ...previous]);
    } catch (ex) { setError((ex as Error).message); } finally { setStarting(false); }
  }

  const furnace = source?.furnaces.find(item => item.furnaceId === furnaceId);
  const period: [Dayjs, Dayjs] | undefined = from && to ? [dayjs(from), dayjs(to).subtract(1, 'day')] : undefined;
  const columns = [
    { title: 'Выпуск', key: 'date', fixed: 'left' as const, width: 190, render: (_: unknown, row: Release) =>
      <Button type="link" className="release-link" onClick={() => setDetail(row)}>№{row.outputNumber}<br />{time(row.dateBeg)}</Button> },
    ...oxides.map(component => ({
      title: component + ', %', key: component, width: 150,
      render: (_: unknown, row: Release) => <div className="composition-cell">
        <strong>{number(row.prediction?.components[component].prediction)}</strong><span>факт {number(row.actual[component])}</span>
      </div>,
    })),
    { title: 'Готовность', key: 'status', width: 180, render: (_: unknown, row: Release) =>
      !row.inputsReady ? <Tag color="orange">Нет оборотов: {row.missingTurnovers.join(', ')}</Tag> :
        row.prediction ? <Tag color={row.prediction.prediction_status === 'normal' ? 'blue' : 'gold'}>
          {row.prediction.prediction_status === 'normal' ? 'Рассчитано' : 'Есть замечания'}</Tag> : <Tag>Без прогноза</Tag> },
  ];

  return <LayoutDefault><main className="slag-forecast">
    <div className="forecast-heading"><div><Text className="eyebrow">ИСТОРИЯ ВЫПУСКОВ</Text>
      <Title level={2}>Прогноз состава шлака</Title><Paragraph type="secondary">CaO · SiO₂ · Al₂O₃ · MgO — расчёт модели рядом с лабораторным анализом.</Paragraph>
    </div><Space wrap><Button icon={<ReloadOutlined />} loading={loading} onClick={() => setRefresh(value => value + 1)}>Обновить</Button>
      <Button type="primary" icon={<ExperimentOutlined />} onClick={() => setPanel(true)}>Перестроить модель</Button></Space></div>
    {error && <Alert type="error" showIcon message={error} description={result ? 'Показана последняя успешно загруженная выборка.' : 'Проверьте доступность C# API и тестовой БД.'} />}
    <Card className="forecast-filters"><Space wrap size="middle">
      <label>Печь <Select aria-label="Печь" value={furnaceId} style={{ width: 140 }}
        options={(source?.furnaces || [{ furnaceId: 1, name: 'Печь №1' }]).map(item => ({ value: item.furnaceId, label: item.name }))}
        onChange={value => { setResult(undefined); navigate({ furnace: value, page: 1 }); }} /></label>
      <label>Период <DatePicker.RangePicker aria-label="Период выпусков" value={period} format="DD.MM.YYYY"
        onChange={value => navigate({ from: value?.[0]?.startOf('day').format('YYYY-MM-DDTHH:mm:ss') || '',
          to: value?.[1]?.add(1, 'day').startOf('day').format('YYYY-MM-DDTHH:mm:ss') || '', page: 1 })} /></label>
      <Button onClick={() => { if (furnace?.to) navigate({ from: dayjs(furnace.to).subtract(30, 'day').startOf('day').format('YYYY-MM-DDTHH:mm:ss'),
        to: dayjs(furnace.to).add(1, 'day').startOf('day').format('YYYY-MM-DDTHH:mm:ss'), page: 1 }); }}>Последние 30 дней данных</Button>
    </Space></Card>
    <div className="forecast-stats">
      <Card><Statistic title="Выпусков в периоде" value={result?.totalCount ?? '—'} /><Text type="secondary">БД: {time(furnace?.from)} — {time(furnace?.to)}</Text></Card>
      <Card><Statistic title="Анализов в БД этой печи" value={furnace?.analyses ?? '—'} /><Text type="secondary">Подготовленных выпусков: {furnace?.preparedReleases ?? '—'}</Text></Card>
      <Card><Text type="secondary">Действующая модель</Text><Paragraph className="model-version">{result?.modelVersion || model?.version || 'Модель не выбрана'}</Paragraph>
        <Text type="secondary">Обучение по {time(model?.info.training_end)}</Text></Card>
    </div>
    <Alert type="info" showIcon message="Ретроспективный расчёт"
      description="Входы шихты привязаны к концу выпуска. История пересчитывается указанной моделью; она не доказывает выдачу прогноза до лабораторного анализа." />
    {result?.predictionError && <Alert type="warning" showIcon message={result.predictionError} />}
    <Card title="Состав на текущей странице" extra={<Select aria-label="Компонент графика" value={oxide} onChange={setOxide}
      options={oxides.map(value => ({ value, label: value }))} />}>
      <Spin spinning={loading}><CompositionChart rows={result?.releases || []} oxide={oxide} /></Spin>
    </Card>
    <Card title="Выпуски и результаты" extra={<Text type="secondary">Обновлено {time(result?.updatedAtUtc)}</Text>}>
      <Text type="secondary">В каждой ячейке: расчёт модели сверху, лабораторный факт снизу. «—» означает отсутствие данных.</Text>
      <Table<Release> rowKey={row => row.furnaceId + ':' + row.dateBeg} columns={columns} dataSource={result?.releases || []}
        loading={loading} scroll={{ x: 970 }} pagination={{ current: page, pageSize: 25, total: result?.totalCount || 0,
          showSizeChanger: false, responsive: true, showLessItems: true, onChange: value => navigate({ page: value }), showTotal: total => 'Всего: ' + total }} />
    </Card>
    <Drawer title={'Выпуск №' + (detail?.outputNumber || '')} open={!!detail} onClose={() => setDetail(undefined)} width={620}>
      {detail && <><Descriptions column={1} items={[
        { label: 'Начало / конец', children: time(detail.dateBeg) + ' / ' + time(detail.dateEnd) },
        { label: 'Модель', children: detail.prediction?.model_version || '—' },
        { label: 'Время расчёта', children: time(detail.computedAtUtc) },
        { label: 'Недостающие обороты', children: detail.missingTurnovers.join(', ') || 'Все семь доступны' },
      ]} /><Table pagination={false} rowKey="oxide" dataSource={oxides.map(component => ({
        oxide: component, actual: detail.actual[component], forecast: detail.prediction?.components[component].prediction,
        lower: detail.prediction?.components[component].lower90, upper: detail.prediction?.components[component].upper90,
      }))} columns={[{ title: 'Компонент', dataIndex: 'oxide' }, { title: 'Расчёт, %', dataIndex: 'forecast', render: number },
        { title: 'Факт, %', dataIndex: 'actual', render: number }, { title: 'Интервал 90%', render: (_, row) => number(row.lower) + '…' + number(row.upper) }]} />
        <Paragraph type="secondary">Интервалы отражают эмпирические ошибки модели; для текущих условий их покрытие требует отдельной проверки.</Paragraph>
        {!!detail.prediction?.caution_reasons.length && <Alert type="warning" message="Диагностика модели" description={detail.prediction.caution_reasons.join(', ')} />}
      </>}
    </Drawer>
    <Drawer title={'Перестройка · Печь №' + furnaceId} open={panel} onClose={() => setPanel(false)} width={680}>
      <Paragraph>Сервер подготовит снимок данных, обучит кандидата и проверит его на поздних выпусках. Закрытие окна не остановит задание.</Paragraph>
      <Form form={form} layout="vertical" onFinish={start} initialValues={{ maxReleases: 2000, activateIfAccepted: true, recalculateInputs: false }}>
        <Form.Item name="period" label="Период обучения (пусто — вся доступная история)"><DatePicker.RangePicker format="DD.MM.YYYY" /></Form.Item>
        <Form.Item name="maxReleases" label="Максимум последних выпусков" rules={[{ required: true }]}><InputNumber min={150} max={10000} step={100} /></Form.Item>
        <Form.Item name="recalculateInputs" label="Повторно рассчитать шихту из сырых загрузок" valuePropName="checked"><Switch /></Form.Item>
        <Paragraph type="secondary">По умолчанию используются готовые массы из SiPredictions. Повторный расчёт использует существующий C# алгоритм и требует полной истории загрузок и анализов материалов.</Paragraph>
        <Form.Item name="activateIfAccepted" label="Включить модель, если проверка пройдена" valuePropName="checked"><Switch /></Form.Item>
        <Button type="primary" htmlType="submit" loading={starting} disabled={!!job && !terminal(job)}>Запустить перестройку</Button>
      </Form>
      {!!jobs.length && <Select className="job-select" aria-label="Задание перестройки" value={job?.id} style={{ width: '100%' }}
        options={jobs.map(item => ({ value: item.id, label: time(item.createdAtUtc) + ' · Печь №' + item.request.furnaceId + ' · ' + statusName[item.status] }))}
        onChange={id => { const value = jobs.find(item => item.id === id)!; setJob(value); setEvents(value.events); localStorage.setItem('slag-rebuild-job', id); }} />}
      {job && <div className="job-status"><Title level={4}>{statusName[job.status]}</Title><Text type="secondary">{streamState}</Text>
        <Progress percent={job.progress} status={['failed', 'interrupted'].includes(job.status) ? 'exception' : terminal(job) ? 'normal' : 'active'} />
        {job.error && <Alert type="error" message={job.error} />}
        {job.report && <><Alert type={job.activated ? 'success' : 'warning'} message={job.activated ? 'Модель включена' : 'Действующая модель сохранена'}
          description={job.report.reasons.join(' ') || 'Проверка пройдена; включение отключено в параметрах задания.'} />
          <Paragraph>Проверено выпусков: {job.report.validationRows}. {job.report.prospective ? 'Период позже обучения действующей модели.' : 'Проверка ретроспективная.'}</Paragraph>
          <Table size="small" pagination={false} rowKey="oxide" dataSource={oxides.map(component => ({
            oxide: component, candidate: job.report!.candidate[component], reference: (job.report!.incumbent || job.report!.baseline)[component],
          }))} columns={[{ title: 'Компонент', dataIndex: 'oxide' }, { title: 'MAE кандидата', render: (_, row) => number(row.candidate.mae) },
            { title: 'MAE сравнения', render: (_, row) => number(row.reference.mae) }, { title: 'RMSE кандидата', render: (_, row) => number(row.candidate.rmse) }]} />
        </>}
        {job.candidateVersion && <Paragraph copyable className="model-version">Кандидат: {job.candidateVersion}</Paragraph>}
        <ol className="job-events">{events.map(item => <li key={item.id}><Text type="secondary">{dayjs(item.atUtc).format('HH:mm:ss')}</Text> {item.message}</li>)}</ol>
      </div>}
      {model?.previousVersion && <Button danger disabled={!!job && !terminal(job)} onClick={async () => {
        try { setModel(await post<Model>('/models/' + furnaceId + '/rollback')); setRefresh(value => value + 1); }
        catch (ex) { setError((ex as Error).message); }
      }}>Вернуть предыдущую модель</Button>}
    </Drawer>
  </main></LayoutDefault>;
}
