import { ProColumnsValue } from '@/components/PaginatedTable';
import ChargeDataTable from '@/components/tables/ChargeDataTable';
import { defaultRequestParams } from '@/constants';
import LayoutDefault from '@/layouts/LayoutDefault';
import { MinusCircleOutlined, PlusOutlined } from '@ant-design/icons';
import { PageContainer, ProCard, ProColumns, ProForm, ProTable } from '@ant-design/pro-components';
import { request } from '@umijs/max';
import { Button, DatePicker, Form, message, Select, Space, Spin, Table, Typography } from 'antd';
import dayjs, { Dayjs } from 'dayjs';
import { useEffect, useState } from 'react';
import { Furnance } from 'typings';
import { MaterialType } from '@/shared/typings/MaterialType';
import { ChargeRow } from '@/shared/typings/ChargeRow';

const { RangePicker } = DatePicker;
const { Title } = Typography;


const isCokeMaterial = (item: ChargeRow) => {
  return (
    item.materialType === MaterialType.Fuel ||
    item.materialType === MaterialType.Ashes
  );
};

const slagXParams = {
  "viscosity_1350": "Вязкость шлака при температуре 1350",
  "viscosity_1400": "Вязкость шлака при температуре 1400",
  "viscosity_1450": "Вязкость шлака при температуре 1450",
  "viscosity_1500": "Вязкость шлака при температуре 1500",
  "viscosity_1550": "Вязкость шлака при температуре 1550",
  "temp_7_puaz": "Температура шлака при вязкости 7 пуаз",
  "temp_25_puaz": "Температура шлака при вязкости 25 пуаз",
  "gradient_7_25": "Градиент 7-25",
  "gradient_1400_1500": "Градиент 1400-1500"
}

const slagParams = {
  "caO": "Содержание CaO в шлаке, %",
  "siO2": "Содержание SiO2 в шлаке, %",
  "al2O3": "Содержание Al2O3 в шлаке, %",
  "mgO": "Содержание MgO в шлаке, %",
  "feO": "Содержание FeO в шлаке, %",
  "s": "Содержание S в шлаке, %",
  "mnO": "Содержание MnO в шлаке, %",
  "tiO2": "Содержание TiO2 в шлаке, %",
  "base1": "Основность шлака (1), ед.",
  "base2": "Основность шлака (2), ед.",
  "base3": "Основность шлака (3), ед.",
  "slagWeight": "Масса шлака за период, т"
}

const chugunParams = {
  "si": "Содержание Si в чугуне, %",
  "mn": "Содержание Mn в чугуне, %",
  "s": "Содержание S в чугуне, %",
  "p": "Содержание P в чугуне, %",
  "c": "Содержание C в чугуне, %",
  "cr": "Содержание Cr в чугуне, %",
  "ti": "Содержание Ti в чугуне, %",
  "chugunWeight": "Масса чугуна за период, т"
}

const asuParams = {
  "hotBlastRashod": "Расход холодного дутья, м3/ч",
  "hotBlastTemp": "Температура горячего дутья",
  "hotBlastO2": "Содержание кислорода в дутье",
  "hotBlastSteamFlow": "Расход пара на увлажнение",
  "hotBlastPres": "Давление дутья",
  "naturalGasFlow": "Расход ПГ, м3/ч",
}

type IntervalValues = {
  dateRange: [Dayjs, Dayjs];
  excludedDates?: string[];
  furnanceNumber: number;
};

type FormValues = {
  intervals: IntervalValues[];
};

export default function ShihtaPage() {
  const [formRef] = ProForm.useForm<FormValues>();

  const [responses, setResponses] = useState<any[]>([]);
  const [allData, setAllData] = useState<ChargeRow[][]>([]);  
  const [chugunDataList, setChugunDataList] = useState<any>([]);
  const [slagDataList, setSlagDataList] = useState<any>([]);
  const [slagXDataList, setSlagXDataList] = useState<any>([]);
  const [asuDataList, setAsuDataList] = useState<any>([]);

  const [pageLoading, setPageLoading] = useState<boolean>(true);
  const [dataLoading, setDataLoading] = useState<boolean>(false);
  const [furnances, setFurnances] = useState<Furnance[]>([]);

  // Получение списка печей
  useEffect(() => {
    request('/api/Data/GetFurnancesCodes', { method: 'GET' })
      .then((response: Furnance[]) => setFurnances(response))
      .catch(() =>
        message.error('Произошла ошибка при получении списка доменных печей'),
      );
  }, []);

  // Установка значений по умолчанию
  useEffect(() => {
    const defaultValues: FormValues = {
      intervals: [
        {
          dateRange: [dayjs().subtract(7, 'day'), dayjs()],
          furnanceNumber: 1,
        }
      ],
    };
    formRef.setFieldsValue(defaultValues);
    onFormFinish(defaultValues);
  }, []);

  const processResponse = (response: any) => {
    // --- ПРОВЕРКА: ЕСЛИ НЕТ ДАННЫХ ---
    if (!response || !Array.isArray(response) || response.length === 0) {
      return {
        chugun: [],
        slag: [],
        slagX: [],
        asu: [],
        charge: []
      };
    }

    // --- ОСНОВНЫЕ ПАРАМЕТРЫ (Чугун, Шлак, АСУ) ---
    const chugun = Object.entries(chugunParams).map(([key, value]) => ({
      key,
      name: value,
      values: response.map((x: any) => x.castIron?.[key]?.toFixed(3) ?? '-')
    }));

    const slag = Object.entries(slagParams).map(([key, value]) => ({
      key,
      name: value,
      values: response.map((x: any) => x.slag?.[key]?.toFixed(3) ?? '-')
    }));

    const slagX = Object.entries(slagXParams).map(([key, value]) => ({
      key,
      name: value,
      values: response.map((x: any) => x.slagData?.[key]?.toFixed(3) ?? '-')
    }));

    const asu = Object.entries(asuParams).map(([key, value]) => ({
      key,
      name: value,
      values: response.map((x: any) => x.asu?.[key]?.toFixed(3) ?? '-')
    }));

      // --- МАТЕРИАЛЫ ШИХТЫ ПО ПЕРИОДАМ ---
  const charge: ChargeRow[][] = response.map((item: any) => {
    const charges = Array.isArray(item.charges)
      ? item.charges
      : [];

    return charges.map((charge: any) => ({
      materialId: charge.materialId,
      materialName: charge.materialName,
      materialType: charge.materialType,

      weight: charge.weight,
      udWeight: charge.udWeight,

      fe: charge.fe,
      caO: charge.caO,
      siO2: charge.siO2,
      al2O3: charge.al2O3,
      mgO: charge.mgO,
      s: charge.s,
      tiO2: charge.tiO2,
      mnO: charge.mnO,
    }));
  });

  return {
    chugun,
    slag,
    slagX,
    asu,
    charge,
  };
  }; 

  const onFormFinish = (data: FormValues) => {
    setDataLoading(true);
    setResponses([]);
    setAllData([]);
    setChugunDataList([]);
    setSlagDataList([]);
    setSlagXDataList([]);
    setAsuDataList([]);
    setPageLoading(false);

    const requestData = {
      filter: data.intervals.map((interval) => ({
        furnanceNumber: interval.furnanceNumber,
        from: interval.dateRange[0].format("YYYY-MM-DD"),
        to: interval.dateRange[1].format("YYYY-MM-DD"),
        excludedDates: interval.excludedDates,
      }))
    };

    console.log(requestData);

    return request(`/api/Data/Infos`, {
      method: 'POST',
      data: requestData,
    })
      .then((results) => {
        setResponses(results.items);
        const processed = processResponse(results.items);
        console.log(processed);

        setAllData(processed.charge);
        setChugunDataList(processed.chugun);
        setSlagDataList(processed.slag);
        setSlagXDataList(processed.slagX);
        setAsuDataList(processed.asu);
      })
      .catch(() => message.error('request failed, try again later'))
      .finally(() => setDataLoading(false));
  };

  const renderDataSection = (title: string, dataList: any[]) => {
    if (!dataList.length) return <></>;

    const periodColumns = dataList[0].values.map((_, index) => ({
      title: `Период ${index + 1}`,
      render: (value: any, record: any) => (<>{record.values[index]}</>)
    }));

    const columns = [
      { title: 'Параметр', dataIndex: 'name' },
      ...periodColumns
    ];

    return (
      <>
        <Title level={3}>{title}</Title>
        <div style={{ display: 'flex', gap: '40px', flexWrap: 'wrap' }}>
          <div style={{ flex: 1, minWidth: '300px' }}>
            <Table
              columns={columns}
              dataSource={dataList}
              pagination={false}
              rowKey="key"
              size="small"
            />
          </div>
        </div>
      </>
    );
  };

  return (
    <LayoutDefault>
      <PageContainer
        title="Информация о шихте за период"
        style={{
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
          flexDirection: 'column',
        }}
      >
        {pageLoading ? (
          <Spin tip="Загрузка..." fullscreen />
        ) : (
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
            <Form<FormValues>
              onFinish={onFormFinish}
              form={formRef}
            >
              <Form.List name="intervals">
                {(fields, { add, remove }) => (
                  <>
                    <div style={{ display: 'flex', gap: '16px', marginBottom: 8, flexWrap: 'wrap' }}>
                      <div style={{ width: 280, fontWeight: 500 }}>Период</div>
                      <div style={{ width: 220, fontWeight: 500 }}>Исключить</div>
                      <div style={{ width: 160, fontWeight: 500 }}>Номер печи</div>
                      <div style={{ width: 32 }}></div>
                    </div>

                    {fields.map(({ key, name, ...restField }) => (
                      <div key={key} style={{ display: 'flex', gap: '16px', marginBottom: 16, flexWrap: 'wrap', alignItems: 'flex-start' }}>
                        <div style={{ width: 280 }}>
                          <Form.Item
                            {...restField}
                            name={[name, 'dateRange']}
                            rules={[{ required: true, message: 'Выберите период' }]}
                            style={{ marginBottom: 0 }}
                          >
                            <RangePicker format="DD.MM.YYYY" style={{ width: '100%' }} />
                          </Form.Item>
                        </div>

                        <div style={{ width: 220 }}>
                          <Form.Item
                            {...restField}
                            name={[name, 'excludedDates']}
                            getValueProps={(value) => ({ value: value && value.map((x: any) => dayjs(x, 'YYYY-MM-DD')) })}
                            normalize={(value) => value && value.map((x: any) => x.format('YYYY-MM-DD'))}
                            style={{ marginBottom: 0 }}
                          >
                            <DatePicker multiple format="DD.MM.YYYY" placeholder="Исключить" style={{ width: '100%' }} />
                          </Form.Item>
                        </div>

                        <div style={{ width: 160 }}>
                          <Form.Item
                            {...restField}
                            name={[name, 'furnanceNumber']}
                            rules={[{ required: true, message: 'Выберите печь' }]}
                            style={{ marginBottom: 0 }}
                          >
                            <Select
                              options={furnances.map((x) => ({
                                value: x.furnanceNumber,
                                label: x.furnanceName,
                              }))}
                              placeholder="Номер печи"
                              style={{ width: '100%' }}
                            />
                          </Form.Item>
                        </div>

                        <div style={{ width: 32, display: 'flex', alignItems: 'center', height: 32 }}>
                          <MinusCircleOutlined onClick={() => remove(name)} style={{ color: '#ff4d4f', fontSize: 18, cursor: 'pointer' }} />
                        </div>
                      </div>
                    ))}
                    <Form.Item>
                      <Button
                        type="dashed"
                        onClick={() => add()}
                        block
                        icon={<PlusOutlined />}
                        disabled={fields.length >= 3}
                      >
                        {fields.length >= 3 ? 'Достигнут лимит (3 периода)' : ' Добавить период'}
                      </Button>
                    </Form.Item>
                  </>
                )}
              </Form.List>
              <Button
                loading={dataLoading}
                disabled={dataLoading}
                htmlType="submit"
                type="primary"
                style={{ marginTop: 16 }}
              >
                Получить
              </Button>
            </Form>

            {/* Таблицы шихты для всех периодов */}
            <Title level={2}>Шихта</Title>

            <div
              style={{
                display: 'flex',
                gap: '40px',
                flexWrap: 'wrap',
              }}
            >
              {allData.map((data: ChargeRow[], index) => {
                const jrmData = data.filter((item) => !isCokeMaterial(item));
                const cokeData = data.filter((item) => isCokeMaterial(item));

                return (
                  <div
                    key={index}
                    style={{
                      flex: 1,
                      minWidth: '100%',
                    }}
                  >
                    <Title level={4}>Период {index + 1}</Title>

                    <Title level={5}>ЖРМ и флюсы</Title>
                    <ChargeDataTable dataSource={jrmData} />

              
                    <Title
                      level={5}
                      style={{ marginTop: 32 }}
                    >
                      Кокс
                    </Title>
                    <ChargeDataTable dataSource={cokeData} />

                  </div>
                );
              })}
            </div>

            {/* АСУ */}
            {renderDataSection('АСУ', asuDataList)}

            {/* Чугун */}
            {renderDataSection('Чугун', chugunDataList)}

            {/* Шлак */}
            {renderDataSection('Шлак', slagDataList)}

            {/* Свойства шлака */}
            {renderDataSection('Свойства шлака', slagXDataList)}

          </ProCard>
        )}
      </PageContainer>
    </LayoutDefault>
  );
}