import { ProColumns, ProTable } from "@ant-design/pro-components"
import { ProColumnsValue } from "../PaginatedTable";
import { Table } from "antd";
import { ChargeRow } from "@/shared/typings/ChargeRow";

const getAverage = (
    data: ChargeRow[],
    field: keyof ChargeRow,
): number | null => {
    const values = data
        .map((item) => item[field])
        .filter(
            (value): value is number =>
                typeof value === 'number' && Number.isFinite(value),
        );

    if (values.length === 0) {
        return null;
    }

    return values.reduce((sum, value) => sum + value, 0) / values.length;
};

const getWeightedAverage = (
    data: ChargeRow[],
    field: keyof ChargeRow,
): number | null => {
    const totalUdWeight = data.reduce((sum, item) => {
        const udWeight = item.udWeight;

        return typeof udWeight === 'number' && Number.isFinite(udWeight)
            ? sum + udWeight
            : sum;
    }, 0);

    if (totalUdWeight <= 0) {
        return null;
    }

    const weightedSum = data.reduce((sum, item) => {
        const value = item[field];
        const udWeight = item.udWeight;

        if (
            typeof value === 'number' &&
            Number.isFinite(value) &&
            typeof udWeight === 'number' &&
            Number.isFinite(udWeight)
        ) {
            return sum + value * udWeight;
        }

        return sum;
    }, 0);

    return weightedSum / totalUdWeight;
};


const formatSummaryValue = (
    value: number | null,
    digits: number = 3,
) => {
    return value === null ? '-' : value.toFixed(digits);
};

const getSum = (
    data: ChargeRow[],
    field: keyof ChargeRow,
): number => {
    return data.reduce((sum, item) => {
        const value = item[field];

        return typeof value === 'number' && Number.isFinite(value)
            ? sum + value
            : sum;
    }, 0);
};

const columns: ProColumnsValue<any>[] = [
    {
        title: 'Наименование',
        value: 'materialName',
        renderText(text, record) {
            return record?.materialName ?? "-";
        },
    },
    {
        title: 'Масса, кг',
        value: 'weight',
        renderText(text, record) {
            return record?.weight?.toFixed(1) ?? "-";
        }
    },
    {
        title: 'Удельный расход, кг/т чугуна',
        value: 'udWeight',
        renderText(text, record) {
            return record?.udWeight?.toFixed(2) ?? "-";
        },
    },
    {
        title: 'Fe, %',
        value: 'fe',
        renderText(text, record) {
            return record?.fe?.toFixed(2) ?? "-";
        },
    },
    {
        title: 'CaO, %',
        value: 'caO',
        renderText(text, record) {
            return record?.caO?.toFixed(3) ?? "-";
        },
    },
    {
        title: 'SiO2, %',
        value: 'siO2',
        renderText(text, record) {
            return record?.siO2?.toFixed(3) ?? "-";
        },
    },
    {
        title: 'Al2O3, %',
        value: 'al2O3',
        renderText(text, record) {
            return record?.al2O3?.toFixed(3) ?? "-";
        },
    },
    {
        title: 'MgO, %',
        value: 'mgO',
        renderText(text, record) {
            return record?.mgO?.toFixed(3) ?? "-";
        },
    },
    {
        title: 'S, %',
        value: 's',
        renderText(text, record) {
            return record?.s?.toFixed(3) ?? "-";
        },
    },
    {
        title: 'TiO2, %',
        value: 'tiO2',
        renderText(text, record) {
            return record?.tiO2?.toFixed(3) ?? "-";
        },
    },
    {
        title: 'MnO, %',
        value: 'mnO',
        renderText(text, record) {
            return record?.mnO?.toFixed(3) ?? "-";
        },
    },
];

const renderChargeSummary = (pageData: readonly ChargeRow[]) => {
    const data = [...pageData];

    return (
        <Table.Summary>
            <Table.Summary.Row>
                <Table.Summary.Cell index={0}>
                    <strong>Итого</strong>
                </Table.Summary.Cell>

                <Table.Summary.Cell index={1}>
                    <strong>
                        {formatSummaryValue(getSum(data, 'weight'), 1)}
                    </strong>
                </Table.Summary.Cell>

                <Table.Summary.Cell index={2}>
                    <strong>
                        {formatSummaryValue(getSum(data, 'udWeight'), 2)}
                    </strong>
                </Table.Summary.Cell>

                <Table.Summary.Cell index={3}>
                    {formatSummaryValue(getWeightedAverage(data, 'fe'))}
                </Table.Summary.Cell>

                <Table.Summary.Cell index={4}>
                    {formatSummaryValue(getWeightedAverage(data, 'caO'))}
                </Table.Summary.Cell>

                <Table.Summary.Cell index={5}>
                    {formatSummaryValue(getWeightedAverage(data, 'siO2'))}
                </Table.Summary.Cell>

                <Table.Summary.Cell index={6}>
                    {formatSummaryValue(getWeightedAverage(data, 'al2O3'))}
                </Table.Summary.Cell>

                <Table.Summary.Cell index={7}>
                    {formatSummaryValue(getWeightedAverage(data, 'mgO'))}
                </Table.Summary.Cell>

                <Table.Summary.Cell index={8}>
                    {formatSummaryValue(getWeightedAverage(data, 's'))}
                </Table.Summary.Cell>

                <Table.Summary.Cell index={9}>
                    {formatSummaryValue(getWeightedAverage(data, 'tiO2'))}
                </Table.Summary.Cell>

                <Table.Summary.Cell index={10}>
                    {formatSummaryValue(getWeightedAverage(data, 'mnO'))}
                </Table.Summary.Cell>
            </Table.Summary.Row>
        </Table.Summary>
    );
};

export default (props: any) => {
    return <ProTable<ChargeRow>
        search={false}
        style={{ overflowX: 'auto' }}
        dataSource={props.dataSource}
        pagination={false}
        toolBarRender={false}
        rowKey="materialId"
        columns={columns as ProColumns<ChargeRow>[]}
        summary={renderChargeSummary}
    />
}