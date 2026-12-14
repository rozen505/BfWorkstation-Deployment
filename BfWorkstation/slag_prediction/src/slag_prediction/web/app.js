const OXIDES = ["CaO", "SiO2", "Al2O3", "MgO"];
const OXIDE_LABELS = {
  CaO: "CaO",
  SiO2: "SiO₂",
  Al2O3: "Al₂O₃",
  MgO: "MgO",
};
const REASON_LABELS = {
  after_long_stop: "прогноз выполнен после длительной остановки",
  large_burden_change: "состав шихты заметно отличается от опорного режима",
  many_missing_features: "во входе много пропущенных признаков",
  out_of_range_features: "значительная часть признаков вне обучающего диапазона",
  negative_interval_data_error: "обнаружен отрицательный межвыпусковой интервал",
  missing_model_columns: "не найдены признаки, ожидаемые моделью",
};

const state = {
  samples: [],
  activeSample: null,
  model: null,
};

const elements = {
  form: document.querySelector("#prediction-form"),
  sampleSelect: document.querySelector("#sample-select"),
  resetButton: document.querySelector("#reset-button"),
  predictButton: document.querySelector("#predict-button"),
  formMessage: document.querySelector("#form-message"),
  serviceState: document.querySelector("#service-state"),
  themeToggle: document.querySelector("#theme-toggle"),
  resultBody: document.querySelector("#result-body"),
  predictionStatus: document.querySelector("#prediction-status"),
  meanError: document.querySelector("#mean-error"),
  rmseError: document.querySelector("#rmse-error"),
  maxError: document.querySelector("#max-error"),
  maxErrorComponent: document.querySelector("#max-error-component"),
  modelVersion: document.querySelector("#model-version"),
  modelMode: document.querySelector("#model-mode"),
  basicityComparison: document.querySelector("#basicity-comparison"),
  basicityDelta: document.querySelector("#basicity-delta"),
  oxideSumComparison: document.querySelector("#oxide-sum-comparison"),
  oxideSumDelta: document.querySelector("#oxide-sum-delta"),
  coverage80: document.querySelector("#coverage-80"),
  coverage90: document.querySelector("#coverage-90"),
  missingShare: document.querySelector("#missing-share"),
  rangeShare: document.querySelector("#range-share"),
  uncertaintyFactor: document.querySelector("#uncertainty-factor"),
  diagnosticNotice: document.querySelector("#diagnostic-notice"),
  intervalList: document.querySelector("#interval-list"),
};

function createNumberField(name, label, step = "0.01") {
  const wrapper = document.createElement("div");
  wrapper.className = "field";
  const inputId = `field-${name}`;
  wrapper.innerHTML = `
    <label for="${inputId}">${label}</label>
    <input id="${inputId}" name="${name}" type="number" step="${step}" required>
  `;
  return wrapper;
}

function buildForm() {
  const release = document.querySelector("#release-fields");
  const dateWrapper = document.createElement("div");
  dateWrapper.className = "field";
  dateWrapper.innerHTML = `
    <label for="field-DateBeg">Начало выпуска</label>
    <input id="field-DateBeg" name="DateBeg" type="datetime-local" step="1" required>
  `;
  release.append(dateWrapper);
  release.append(createNumberField("interval_1", "До предыдущего выпуска", "1"));
  release.append(createNumberField("interval_2", "Между выпусками 1 и 2", "1"));
  release.append(createNumberField("interval_3", "Между выпусками 2 и 3", "1"));

  const availability = document.querySelector("#history-availability");
  [
    [1, "Предыдущий анализ доступен"],
    [2, "Второй анализ доступен"],
    [3, "Третий анализ доступен"],
  ].forEach(([index, label]) => {
    const field = document.createElement("label");
    field.className = "check-field";
    field.innerHTML = `<input type="checkbox" name="exist_${index}"> <span>${label}</span>`;
    field.querySelector("input").addEventListener("change", () => syncHistoryAvailability(index));
    availability.append(field);
  });

  const historyBody = document.querySelector("#history-matrix tbody");
  OXIDES.forEach((oxide) => {
    const row = document.createElement("tr");
    row.innerHTML = `<th scope="row">${OXIDE_LABELS[oxide]}</th>`;
    [2, 3, 4].forEach((lag) => {
      const cell = document.createElement("td");
      cell.innerHTML = `<input aria-label="${OXIDE_LABELS[oxide]}, анализ ${lag - 1}" name="lab_${oxide}_${lag}" type="number" step="0.01">`;
      row.append(cell);
    });
    historyBody.append(row);
  });

  const burdenBody = document.querySelector("#burden-matrix tbody");
  OXIDES.forEach((oxide) => {
    const row = document.createElement("tr");
    row.innerHTML = `<th scope="row">${OXIDE_LABELS[oxide]}</th>`;
    for (let lag = 1; lag <= 7; lag += 1) {
      const cell = document.createElement("td");
      cell.innerHTML = `<input aria-label="${OXIDE_LABELS[oxide]}, оборот ${lag}" name="${oxide}_${lag}" type="number" step="0.01" required>`;
      row.append(cell);
    }
    burdenBody.append(row);
  });

  const actual = document.querySelector("#actual-fields");
  OXIDES.forEach((oxide) => {
    actual.append(createNumberField(`actual_${oxide}`, `${OXIDE_LABELS[oxide]}, %`));
  });
}

function syncHistoryAvailability(index) {
  const checkbox = elements.form.elements[`exist_${index}`];
  const lag = index + 1;
  OXIDES.forEach((oxide) => {
    const input = elements.form.elements[`lab_${oxide}_${lag}`];
    input.disabled = !checkbox.checked;
    input.required = checkbox.checked;
    if (!checkbox.checked) input.value = "";
  });
}

function setServiceState(status, text) {
  elements.serviceState.classList.remove("is-online", "is-offline");
  if (status) elements.serviceState.classList.add(status);
  elements.serviceState.querySelector("span:last-child").textContent = text;
}

function setTheme(theme) {
  const isDark = theme === "dark";
  document.documentElement.dataset.theme = isDark ? "dark" : "light";
  elements.themeToggle.checked = isDark;
  localStorage.setItem("slag-ui-theme", isDark ? "dark" : "light");
}

async function fetchJson(url, options = {}) {
  const response = await fetch(url, options);
  if (!response.ok) {
    let detail = `HTTP ${response.status}`;
    try {
      const payload = await response.json();
      detail = typeof payload.detail === "string" ? payload.detail : JSON.stringify(payload.detail);
    } catch (_) {
      detail = response.statusText || detail;
    }
    throw new Error(detail);
  }
  return response.json();
}

function toDateTimeLocal(value) {
  return String(value).replace("Z", "").slice(0, 19);
}

function setFormValue(name, value) {
  const input = elements.form.elements[name];
  if (!input) return;
  if (input.type === "checkbox") {
    input.checked = Number(value) === 1;
  } else if (name === "DateBeg") {
    input.value = toDateTimeLocal(value);
  } else {
    input.value = value ?? "";
  }
}

function loadSample(sample) {
  state.activeSample = sample;
  Object.entries(sample.record).forEach(([name, value]) => setFormValue(name, value));
  OXIDES.forEach((oxide) => setFormValue(`actual_${oxide}`, sample.actual[oxide]));
  [1, 2, 3].forEach(syncHistoryAvailability);
  resetResults();
  elements.formMessage.textContent = "";
}

function readNumber(name, required = true) {
  const input = elements.form.elements[name];
  if (!input || input.disabled || input.value === "") {
    if (required) throw new Error(`Заполните поле «${input?.getAttribute("aria-label") || name}».`);
    return null;
  }
  const value = Number(input.value);
  if (!Number.isFinite(value)) throw new Error(`Поле ${name} должно содержать число.`);
  return value;
}

function collectPayload() {
  const record = {
    DateBeg: elements.form.elements.DateBeg.value,
    interval_1: readNumber("interval_1"),
    interval_2: readNumber("interval_2"),
    interval_3: readNumber("interval_3"),
  };

  [1, 2, 3].forEach((index) => {
    const enabled = elements.form.elements[`exist_${index}`].checked;
    record[`exist_${index}`] = enabled ? 1 : 0;
    const lag = index + 1;
    OXIDES.forEach((oxide) => {
      record[`lab_${oxide}_${lag}`] = enabled ? readNumber(`lab_${oxide}_${lag}`) : null;
    });
  });

  OXIDES.forEach((oxide) => {
    for (let lag = 1; lag <= 7; lag += 1) {
      record[`${oxide}_${lag}`] = readNumber(`${oxide}_${lag}`);
    }
  });

  const actual = Object.fromEntries(
    OXIDES.map((oxide) => [oxide, readNumber(`actual_${oxide}`, false)])
  );
  return { record, actual };
}

function formatNumber(value, digits = 2) {
  return Number(value).toLocaleString("ru-RU", {
    minimumFractionDigits: digits,
    maximumFractionDigits: digits,
  });
}

function formatPercentShare(value) {
  return `${formatNumber(Number(value) * 100, 1)} %`;
}

function resetResults() {
  elements.predictionStatus.className = "status-badge status-idle";
  elements.predictionStatus.textContent = "Нет расчета";
  elements.meanError.textContent = "—";
  elements.rmseError.textContent = "—";
  elements.maxError.textContent = "—";
  elements.maxErrorComponent.textContent = "по компоненту";
  elements.basicityComparison.textContent = "—";
  elements.basicityDelta.textContent = "факт → прогноз";
  elements.oxideSumComparison.textContent = "—";
  elements.oxideSumDelta.textContent = "факт → прогноз";
  elements.coverage80.textContent = "—";
  elements.coverage90.textContent = "—";
  elements.resultBody.innerHTML = '<tr class="empty-row"><td colspan="5">Заполните данные и выполните расчет.</td></tr>';
  elements.missingShare.textContent = "—";
  elements.rangeShare.textContent = "—";
  elements.uncertaintyFactor.textContent = "—";
  elements.diagnosticNotice.className = "notice notice-neutral";
  elements.diagnosticNotice.textContent = "После расчета здесь появятся предупреждения модели.";
  elements.intervalList.innerHTML = '<p class="muted">Будут показаны 80- и 90-процентные интервалы.</p>';
}

function renderPrediction(result, actual) {
  const isCaution = result.prediction_status === "caution";
  elements.predictionStatus.className = `status-badge ${isCaution ? "status-caution" : "status-normal"}`;
  elements.predictionStatus.textContent = isCaution ? "Требует проверки" : "Штатный вход";
  elements.modelVersion.textContent = result.model_version;

  const errors = [];
  const predicted = {};
  let coverage80 = 0;
  let coverage90 = 0;
  elements.resultBody.innerHTML = "";
  OXIDES.forEach((oxide) => {
    const component = result.components[oxide];
    predicted[oxide] = component.prediction;
    const actualValue = actual[oxide];
    const hasActual = Number.isFinite(actualValue);
    const delta = hasActual ? component.prediction - actualValue : null;
    if (delta !== null) {
      errors.push({ oxide, delta, absolute: Math.abs(delta) });
      if (actualValue >= component.lower80 && actualValue <= component.upper80) coverage80 += 1;
      if (actualValue >= component.lower90 && actualValue <= component.upper90) coverage90 += 1;
    }
    const row = document.createElement("tr");
    const deltaClass = delta === null ? "" : delta >= 0 ? "delta-positive" : "delta-negative";
    row.innerHTML = `
      <td>${OXIDE_LABELS[oxide]}</td>
      <td>${hasActual ? formatNumber(actualValue) : "—"}</td>
      <td>${formatNumber(component.prediction)}</td>
      <td class="${deltaClass}">${delta === null ? "—" : `${delta >= 0 ? "+" : ""}${formatNumber(delta)}`}</td>
      <td>${delta === null ? "—" : formatNumber(Math.abs(delta))}</td>
    `;
    elements.resultBody.append(row);
  });

  elements.meanError.textContent = errors.length
    ? formatNumber(errors.reduce((sum, item) => sum + item.absolute, 0) / errors.length)
    : "—";
  elements.rmseError.textContent = errors.length
    ? formatNumber(Math.sqrt(errors.reduce((sum, item) => sum + item.delta ** 2, 0) / errors.length))
    : "—";
  const maximum = errors.reduce(
    (current, item) => (!current || item.absolute > current.absolute ? item : current),
    null
  );
  elements.maxError.textContent = maximum ? formatNumber(maximum.absolute) : "—";
  elements.maxErrorComponent.textContent = maximum
    ? `${OXIDE_LABELS[maximum.oxide]}, абсолютное, п.п.`
    : "по компоненту";

  const hasComposition = OXIDES.every((oxide) => Number.isFinite(actual[oxide]));
  if (hasComposition) {
    const actualBasicity = actual.CaO / actual.SiO2;
    const predictedBasicity = predicted.CaO / predicted.SiO2;
    const basicityDifference = predictedBasicity - actualBasicity;
    elements.basicityComparison.textContent = `${formatNumber(actualBasicity)} → ${formatNumber(predictedBasicity)}`;
    elements.basicityDelta.textContent = `Δ ${basicityDifference >= 0 ? "+" : ""}${formatNumber(basicityDifference)}`;

    const actualSum = OXIDES.reduce((sum, oxide) => sum + actual[oxide], 0);
    const predictedSum = OXIDES.reduce((sum, oxide) => sum + predicted[oxide], 0);
    const sumDifference = predictedSum - actualSum;
    elements.oxideSumComparison.textContent = `${formatNumber(actualSum)}% → ${formatNumber(predictedSum)}%`;
    elements.oxideSumDelta.textContent = `Δ ${sumDifference >= 0 ? "+" : ""}${formatNumber(sumDifference)} п.п.`;
  }
  elements.coverage80.textContent = `${coverage80} из ${errors.length}`;
  elements.coverage90.textContent = `${coverage90} из ${errors.length}`;

  const diagnostics = result.diagnostics;
  elements.missingShare.textContent = formatPercentShare(diagnostics.missing_feature_share);
  elements.rangeShare.textContent = formatPercentShare(diagnostics.out_of_range_feature_share);
  elements.uncertaintyFactor.textContent = formatNumber(diagnostics.uncertainty_factor, 2);

  if (isCaution) {
    const reasons = result.caution_reasons.map((reason) => REASON_LABELS[reason] || reason);
    elements.diagnosticNotice.className = "notice notice-warning";
    elements.diagnosticNotice.textContent = `Нужна ручная проверка: ${reasons.join("; ")}.`;
  } else {
    elements.diagnosticNotice.className = "notice notice-success";
    elements.diagnosticNotice.textContent = "Входные данные находятся в штатной области модели.";
  }

  elements.intervalList.innerHTML = "";
  OXIDES.forEach((oxide) => {
    const component = result.components[oxide];
    const row = document.createElement("div");
    row.className = "interval-row";
    row.innerHTML = `
      <strong>${OXIDE_LABELS[oxide]}</strong>
      <div class="interval-values">80%: ${formatNumber(component.lower80)}–${formatNumber(component.upper80)}; 90%: ${formatNumber(component.lower90)}–${formatNumber(component.upper90)}</div>
    `;
    elements.intervalList.append(row);
  });
}

async function runPrediction(event) {
  event.preventDefault();
  elements.formMessage.textContent = "";
  elements.predictButton.disabled = true;
  elements.predictButton.textContent = "Расчет...";
  try {
    const { record, actual } = collectPayload();
    const payload = await fetchJson("/api/v1/slag/predict", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ records: [record] }),
    });
    renderPrediction(payload.records[0], actual);
  } catch (error) {
    elements.formMessage.textContent = error.message;
    elements.diagnosticNotice.className = "notice notice-error";
    elements.diagnosticNotice.textContent = `Расчет не выполнен: ${error.message}`;
  } finally {
    elements.predictButton.disabled = false;
    elements.predictButton.textContent = "Рассчитать прогноз";
  }
}

async function initialize() {
  buildForm();
  setTheme(localStorage.getItem("slag-ui-theme") || "dark");
  elements.themeToggle.addEventListener("change", () => {
    setTheme(elements.themeToggle.checked ? "dark" : "light");
  });
  elements.form.addEventListener("submit", runPrediction);
  elements.resetButton.addEventListener("click", () => loadSample(state.activeSample));
  elements.sampleSelect.addEventListener("change", () => {
    const sample = state.samples.find((item) => item.id === elements.sampleSelect.value);
    if (sample) loadSample(sample);
  });

  try {
    const [health, model, samplePayload] = await Promise.all([
      fetchJson("/health"),
      fetchJson("/api/v1/slag/model"),
      fetchJson("/api/v1/slag/demo-samples"),
    ]);
    state.model = model;
    state.samples = samplePayload.samples;
    setServiceState("is-online", "API доступен");
    elements.modelVersion.textContent = health.model_version;
    elements.modelMode.textContent = model.operating_mode === "shadow" ? "теневой режим" : model.operating_mode;
    elements.sampleSelect.innerHTML = state.samples
      .map((sample) => `<option value="${sample.id}">${sample.label}</option>`)
      .join("");
    if (state.samples.length) loadSample(state.samples[0]);
  } catch (error) {
    setServiceState("is-offline", "API недоступен");
    elements.formMessage.textContent = `Не удалось загрузить API: ${error.message}`;
    elements.predictButton.disabled = true;
  }
}

initialize();
