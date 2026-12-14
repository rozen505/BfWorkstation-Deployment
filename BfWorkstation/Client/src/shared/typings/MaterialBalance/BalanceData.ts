import { BalanceItem } from "./BalanceItem";

export type BalanceData = {
    income: BalanceItem[];
    incomeTotal: number;
    expense: BalanceItem[];
    expenseTotal: number;
    difference: number;
    differencePercent: number;
};