export const oxides = ['CaO', 'SiO2', 'Al2O3', 'MgO'] as const;
export type Oxide = (typeof oxides)[number];
export type Component = { prediction: number; baseline: number; lower90: number; upper90: number };
export type Prediction = {
  model_version: string; prediction_status: string; caution_reasons: string[];
  diagnostics: { missing_feature_share: number; out_of_range_feature_share: number };
  components: Record<Oxide, Component>;
};
export type Release = {
  furnaceId: number; outputNumber: number; dateBeg: string; dateEnd: string;
  inputsReady: boolean; missingTurnovers: number[]; actual: Record<Oxide, number | null>;
  prediction: Prediction | null; computedAtUtc: string | null; predictionKind: string;
};
export type HistoryResult = {
  releases: Release[]; totalCount: number; offset: number; count: number;
  modelVersion: string | null; predictionError: string | null; updatedAtUtc: string;
};
export type Furnace = {
  furnaceId: number; name: string; releases: number; analyses: number;
  preparedReleases: number; from: string | null; to: string | null;
};
export type Source = { furnaces: Furnace[]; inputAnchor: string; historyAvailability: string; checkedAtUtc: string };
export type Model = {
  furnaceId: number; version: string; previousVersion: string | null; activatedAtUtc: string;
  info: { training_end: string; training_rows: number; feature_count: number };
};
export type Metrics = { mae: number; rmse: number; count: number };
export type ProgressEvent = { id: number; atUtc: string; stage: string; progress: number; message: string };
export type Job = {
  id: string; request: { furnaceId: number }; status: string; stage: string; progress: number;
  createdAtUtc: string; finishedAtUtc: string | null; candidateVersion: string | null;
  activated: boolean; error: string | null; events: ProgressEvent[];
  report: null | {
    accepted: boolean; prospective: boolean; reasons: string[]; validationRows: number;
    candidate: Record<Oxide, Metrics>; incumbent: Record<Oxide, Metrics> | null; baseline: Record<Oxide, Metrics>;
  };
};
export type Rebuild = {
  furnaceId: number; from?: string; to?: string; maxReleases: number;
  activateIfAccepted: boolean; recalculateInputs: boolean;
};

export const base = '/api/slag-forecast';
export async function api<T>(path: string, options?: RequestInit): Promise<T> {
  const response = await fetch(base + path, options);
  if (!response.ok) {
    let details: any;
    try { details = await response.json(); } catch { /* Non-JSON gateway errors. */ }
    throw new Error(details?.message || details?.title || ('Ошибка API: ' + response.status));
  }
  return response.json();
}
export function post<T>(path: string, body?: unknown) {
  return api<T>(path, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) });
}
