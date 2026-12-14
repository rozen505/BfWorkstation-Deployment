import '@umijs/max/typings';
import { Dayjs } from 'dayjs';

export type PathRecord = {
  title: string;
  description: string;
  path: string;
};

export type ChartData<T> = {
  paramName: string,
  value: number,
  date: Dayjs
}

export type Furnance = {
  furnanceName: string;
  furnanceNumber: number;
}

export type PaginationDto = {
    totalCount: number,
    pagesCount: number,
    currentPage: numebr
}

export type RequestFormDto = {
  dateRange: Dayjs[],
  furnanceNumber: number,
  grouping: number,
  offset: number;
  count: number,
  sotringProperty?: string,
  sortingOrder?: string
}

export type RequestDto = {
  from?: string,
  to?: string,
  furnanceNumber: number,
  grouping: number,
  offset: number;
  count: number,
  sotringProperty?: string,
  sortingOrder?: string
}

export type RequestShihtaFormDto = {
  dateRange: Dayjs[],
  furnanceNumber: number,
}

export type RequestShihtaDto = {
  from: string,
  to: string,
  furnanceNumber: number
}

export type PaginatedResponse<T> = {
  data: T[];
  pagesCount: number;
  currentPage: number;
  totalCount: number;
  count: number;
  offset: number;
};

export type CastIron = {
  startedAt: string;
  si?: number;
  mn?: number;
  s?: number;
  p?: number;
  c?: number;
  cr?: number;
  ti?: number;
  v?: number;
  ni?: number;
  cu?: number;
  chugunWeight?: number;
};

export type Slag = {
  startedAt: string;
  s?: number;
  siO2?: number;
  tiO2?: number;
  al2O3?: number;
  caO?: number;
  feO?: number;
  k2O?: number;
  mgO?: number;
  mnO?: number;
  naO?: number;
  base1?: number;
  base2?: number;
  base3?: number;
  tiO2_Ti?: number;
  naO_And_K2O?: number;
  slagWeight?: number;
};

export type Asu = {
  startedAt: string;
  hotBlastRashod: number;
  peripheralGas1Temp: number;
  peripheralGas2Temp: number;
  peripheralGas3Temp: number;
  peripheralGas4Temp: number;
  peripheralGas5Temp: number;
  peripheralGas6Temp: number;
  coulterGas1Temp: number;
  coulterGas2Temp: number;
  coulterGas3Temp: number;
  coulterGas4Temp: number;
  coulterGasCO: number;
  coulterGasCO2: number;
  coulterGasH2: number;
  coulterGasPres: number;
  coulterGasOutput: number;
  hotBlastTemp: number;
  hotBlastO2: number;
  hotBlastSteamFlow: number;
  hotBlastPres: number;
  naturalGasFlow: number;
  commonPresDiff: number;
  fillLevelWest: number;
  fillLevelEast: number;
}