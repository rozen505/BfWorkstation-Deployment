import { BalanceData } from "@/shared/typings/MaterialBalance/BalanceData";
import { BalanceItem } from "@/shared/typings/MaterialBalance/BalanceItem";
import { ProCard } from "@ant-design/pro-components";
import { useModel } from "@umijs/max";
import { Table } from "antd";

// Функция для пересчёта значений в %
const convertToPercent = (items: BalanceItem[], total: number): BalanceItem[] => {
    if (total === 0) return items.map(item => ({ ...item, value: 0 }));
    return items.map(item => ({
        ...item,
        value: (item.value / total) * 100,
    }));
};

export default (props: any) => {
    const { unitMode } = useModel('useMaterialBalanceModel')

    const title = props.title
    const data: BalanceData | null = props.data

    if (!data) return null;

    const incomeData = unitMode === 'percent'
        ? convertToPercent(data.income, data.incomeTotal)
        : data.income;

    const expenseData = unitMode === 'percent'
        ? convertToPercent(data.expense, data.expenseTotal)
        : data.expense;

    const incomeTotal = unitMode === 'percent' ? 100 : data.incomeTotal;
    const expenseTotal = unitMode === 'percent' ? 100 : data.expenseTotal;

    const diffValue = unitMode === 'percent'
        ? (data.expenseTotal === 0 ? 0 : (data.difference / data.expenseTotal) * 100)
        : data.difference;

    // Таблица прихода
    const incomeColumns = [
        { title: 'Статья прихода', dataIndex: 'materialName', key: 'materialName' },
        { title: unitMode === 'kg' ? 'Значение, кг/т' : 'Значение, %', dataIndex: 'value', key: 'value', render: (val: number) => val?.toFixed(2) ?? '-' },
    ];

    const incomeRows = [
        ...incomeData,
        { materialName: <strong>Итого приход</strong>, value: incomeTotal },
    ];

    // Таблица расхода
    const expenseColumns = [
        { title: 'Статья расхода', dataIndex: 'materialName', key: 'materialName' },
        { title: unitMode === 'kg' ? 'Значение, кг/т' : 'Значение, %', dataIndex: 'value', key: 'value', render: (val: number) => val?.toFixed(2) ?? '-' },
    ];

    const expenseRows = [
        ...expenseData,
        { materialName: <strong>Итого расход</strong>, value: expenseTotal },
        { materialName: <strong style={{ color: diffValue < 0 ? '#ff4d4f' : '#52c41a' }}>Невязка</strong>, value: diffValue },
    ];

    return (
        <ProCard key={title} title={`Баланс ${title}`} style={{ marginBottom: 24 }}>
            <div style={{ display: 'flex', gap: '40px', flexWrap: 'wrap' }}>
                <div style={{ flex: 1, minWidth: '300px' }}>
                    <Table
                        columns={incomeColumns}
                        dataSource={incomeRows}
                        pagination={false}
                        rowKey="materialName"
                        size="small"
                    />
                </div>
                <div style={{ flex: 1, minWidth: '300px' }}>
                    <Table
                        columns={expenseColumns}
                        dataSource={expenseRows}
                        pagination={false}
                        rowKey="materialName"
                        size="small"
                    />
                </div>
            </div>
        </ProCard>
    );
}