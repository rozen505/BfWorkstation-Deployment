import { Line } from '@ant-design/plots';
import {
  ProCard,
  ProColumns,
  ProTable
} from '@ant-design/pro-components';
import { request } from '@umijs/max';
import { Button, DatePicker, Flex, Form, message, Pagination, Select } from 'antd';
import { FormInstance } from 'antd/lib';
import { useEffect, useRef, useState } from 'react';
import { ChartData, Furnance, PaginatedResponse, RequestDto } from 'typings';
import ChartLegendItem from '../ChartLegendItem';
import dayjs from 'dayjs';

const { RangePicker } = DatePicker;

export type PaginatedTableProps<T> = {
  columns: ProColumnsValue<T>[];
  onFormFinish: (data: RequestDto) => void;
  form: FormInstance<RequestDto>;
  setOffset: (offset: number) => void;
  setPageSize: (pageSize: number) => void;
  responseData: PaginatedResponse<T>;
  sortingFormItems: boolean;
  extraGroupingOptions?: { value: number; label: string; }[]
};

export type ProColumnsValue<T> = ProColumns<T> & { value?: string };

export default function PaginatedTable<T>({
  columns,
  onFormFinish,
  form,
  setOffset,
  setPageSize,
  responseData,
  sortingFormItems,
  extraGroupingOptions
}: PaginatedTableProps<T>) {
  const [furnances, setFurnances] = useState<Furnance[]>([]);
  const [legend, setLegend] = useState<JSX.Element[]>();
  const [activeChartParams, setActiveChartParams] = useState<string[]>([]);
  const [chartData, setChartData] = useState<ChartData<T>[]>([]);
  const activeChartParamsRef = useRef<string[]>(activeChartParams);

  useEffect(() => {
    request('/api/Data/GetFurnancesCodes', { method: 'GET' })
      .then((response: Furnance[]) => setFurnances(response))
      .catch(() =>
        message.error('Произошла ошибка при получении списка доменных печей'),
      );
  }, []);

  useEffect(() => {
    activeChartParamsRef.current = activeChartParams;
  }, [activeChartParams]);

  useEffect(() => {
    const chartData: ChartData<T>[] = [];

    const chartCols = columns.filter((x) => !!x.value);

    responseData.data.forEach((x) => {
      for (const propName in x)
        if (chartCols.map(x => x.value).includes(propName))
          chartData.push({
            paramName: propName as string,
            value: x[propName] as number,
            date: x['startedAt'],
          });
    });
    setChartData(chartData);

    setLegend(
      chartCols.map((x) => (
        <ChartLegendItem
          label={x.title as string}
          paramName={x.value as string}
          setActiveChartParams={setActiveChartParams}
          activeChartParams={activeChartParamsRef}
        />
      )),
    );
  }, [responseData]);

  return (
    <ProCard
      style={{
        display: 'flex',
        flexDirection: 'column',
        gap: '10rem',
        boxShadow: '0 0 2em lightgray',
        borderRadius: '2em',
      }}
    >
      <Form
        onFinish={onFormFinish}
        onValuesChange={(val) => setOffset(0)}
        form={form}
        style={{
          display: 'flex',
          flexDirection: 'row',
          //justifyContent: 'space-between',
          alignItems: 'end',
          marginBottom: '30px',
          gap: '20px'
        }}
      >
        <Form.Item
          layout="vertical"
          name="dateRange"
          label="Период"
          rules={[{ required: true }]}
        >
          <RangePicker
            required
            format="DD.MM.YYYY"
          />
        </Form.Item>
        <Form.Item
          layout="vertical"
          name="excludedDates"
          label="Исключить"
          getValueProps={(value) => ({ value: value && value.map((x: any) => dayjs(x, 'YYYY-MM-DD')) })}
          normalize={(value) => value && value.map((x: any) => x.format('YYYY-MM-DD'))}
        >
          <DatePicker multiple format="DD.MM.YYYY" />
        </Form.Item>
        <Form.Item
          layout="vertical"
          name="furnanceNumber"
          label="Номер печи"
          rules={[{ required: true }]}
        >
          <Select

            options={furnances.map((x) => ({
              value: x.furnanceNumber,
              label: x.furnanceName,
            }))} />
        </Form.Item>
        <Form.Item
          layout="vertical"
          name="grouping"
          label="Группировка"
        >
          <Select options={[
            { value: 0, label: 'Без группировки' },
            { value: 1, label: 'По дням' },
            ...(extraGroupingOptions ?? [])
          ]}
          />
        </Form.Item>
        <Form.Item style={{ marginTop: '0px' }}>
          <Button
            htmlType="submit"
            type="primary"

          >
            Получить
          </Button>
        </Form.Item>



      </Form>

      <ProTable

        search={false}
        // style={{
        //   overflowX: 'auto',
        // }}
        style={{
          overflowX: 'scroll'
        }}
        dataSource={responseData?.data ?? []}
        pagination={false}
        toolBarRender={false}
        columns={columns as ProColumns<T>[]}
      />
      <Pagination
        current={responseData?.currentPage}
        pageSize={responseData?.count}
        total={responseData?.totalCount}
        showTotal={(total, range) => (
          <Flex>{`${range[0]}-${range[1]}  ${(responseData?.data?.length ?? 1) - 1
            }/${total}`}</Flex>
        )}
        pageSizeOptions={[50, 100, 500]}
        showSizeChanger
        showQuickJumper
        onChange={(page, pageSize) => {
          setPageSize(pageSize);
          setOffset(pageSize * (page - 1));
          form.submit();
        }}
        align="end"
        style={{ marginBottom: '24px' }}
      />
      <Flex justify="space-evenly">
        <Flex
          vertical
          justify="space-evenly"
          align="start"
          style={{ width: '6rem', maxWidth: '10%' }}
        >
          {legend}
        </Flex>
        <Line
          tooltip={{
            title: 'date',
            items: ['value']
          }}
          slider={{
            x: {},
            y: {}
          }}
          containerStyle={{
            width: '90%',
          }}
          data={chartData.filter((x) =>
            activeChartParams.includes(x.paramName),
          )}
          legend={false}
          xField="date"
          yField="value"
          colorField="paramName"
          point={{
            shapeField: 'square',
            sizeField: 4,
          }}
          interaction={{
            tooltip: {
              marker: false,
            },
          }}
          style={{
            lineWidth: 2,
          }}
        />
      </Flex>
    </ProCard>
  );
}
