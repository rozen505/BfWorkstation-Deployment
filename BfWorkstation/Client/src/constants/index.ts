import dayjs from "dayjs";
import { RequestDto, RequestFormDto } from "typings";

export const DEFAULT_NAME = 'Umi Max';

var nowDate = new Date();
var date = new Date(nowDate.getFullYear(), nowDate.getMonth(), nowDate.getDate())

export const defaultRequestParams: RequestFormDto = {
  dateRange: [
    dayjs(date).add(-7, 'day'),
    dayjs(date),
  ],
  furnanceNumber: 1,
  grouping: 0,
  offset: 0,
  count: 50,
};