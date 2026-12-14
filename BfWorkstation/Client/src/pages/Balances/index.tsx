import { PageContainer, ProCard } from '@ant-design/pro-components';
import { request, useModel } from '@umijs/max';
import { Button, DatePicker, Form, message, Select, Spin, Table, Typography, Radio, Flex } from 'antd';
import dayjs from 'dayjs';
import { useEffect, useState } from 'react';
import LayoutDefault from '@/layouts/LayoutDefault';
import { BalanceData } from '@/shared/typings/MaterialBalance/BalanceData';
import MaterialBalanceTable from '@/components/MaterialBalanceTable';

const { RangePicker } = DatePicker;
const { Title } = Typography;



type Furnance = {
  furnanceName: string;
  furnanceNumber: number;
};



const components = ['Fe', 'S', 'CaO'];

export default function BalancesPage() {
  const { unitMode, setUnitMode } = useModel('useMaterialBalanceModel')

  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);
  const [furnances, setFurnances] = useState<Furnance[]>([]);
  
  const [dataMap, setDataMap] = useState<Record<string, BalanceData | null>>({});
  const [lastParams, setLastParams] = useState<any>(null);

  // Получение списка печей
  useEffect(() => {
    request('/api/Data/GetFurnancesCodes', { method: 'GET' })
      .then((response: Furnance[]) => setFurnances(response))
      .catch(() => message.error('Ошибка загрузки списка печей'));
  }, []);

  const fetchData = async (values: any) => {
    setLoading(true);
    setDataMap({});

    const payload = {
      furnanceNumber: values.furnanceNumber,
      from: values.dateRange[0].format('YYYY-MM-DD'),
      to: values.dateRange[1].format('YYYY-MM-DD'),
      // type: ['fe', 's', 'cao', ...]
    };

    try {
      const results = await Promise.all(
        components.map(async (comp) => {
          const response = await request(`/api/Material/${comp}Balance`, {
            method: 'POST',
            data: payload,
          });
          return { comp, data: response };
        })
      );

      const newDataMap: Record<string, BalanceData> = {};
      results.forEach(({ comp, data }) => {
        newDataMap[comp] = data;
      });
      setDataMap(newDataMap);
    } catch (error) {
      message.error('Ошибка расчета балансов');
    } finally {
      setLoading(false);
    }
  };

  const onFinish = (values: any) => {
    setLastParams(values);
    fetchData(values);
  };

  return (
    <LayoutDefault>
      <PageContainer title="Балансы">
        <ProCard
          style={{
            display: 'flex',
            flexDirection: 'column',
            gap: '2rem',
            boxShadow: '0 0 2em lightgray',
            borderRadius: '2em',
            padding: '24px',
          }}
        >
          <Form form={form} onFinish={onFinish} layout="inline" style={{ marginBottom: 24, flexWrap: 'wrap', gap: '12px' }}>
            <Form.Item name="dateRange" label="Период" rules={[{ required: true }]}>
              <RangePicker format="DD.MM.YYYY" />
            </Form.Item>

            <Form.Item name="furnanceNumber" label="Номер печи" rules={[{ required: true }]}>
              <Select
                style={{ width: 150 }}
                options={furnances.map((x) => ({
                  value: x.furnanceNumber,
                  label: x.furnanceName,
                }))}
                placeholder="Выберите печь"
              />
            </Form.Item>

            <Form.Item>
              <Button type="primary" htmlType="submit" loading={loading}>
                Рассчитать
              </Button>
            </Form.Item>
          </Form>

          <Flex gap="middle" align="center" style={{ marginBottom: 16 }}>
            <span>Единицы измерения:</span>
            <Radio.Group value={unitMode} onChange={(e) => setUnitMode(e.target.value)}>
              <Radio.Button value="kg">кг/т</Radio.Button>
              <Radio.Button value="percent">%</Radio.Button>
            </Radio.Group>
          </Flex>

          {loading ? (
            <div style={{ textAlign: 'center', padding: '40px' }}>
              <Spin tip="Загрузка..." />
            </div>
          ) : Object.keys(dataMap).length > 0 ? (
            <>
              {components.map((comp) => <MaterialBalanceTable title={comp} data={dataMap[comp]} />)}
            </>
          ) : (
            <div style={{ textAlign: 'center', color: '#999', padding: '40px' }}>
              Выберите период и нажмите «Рассчитать»
            </div>
          )}
        </ProCard>
      </PageContainer>
    </LayoutDefault>
  );
}