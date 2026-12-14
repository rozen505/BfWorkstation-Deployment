import PaginatedTable, { ProColumnsValue } from "@/components/PaginatedTable";
import { defaultRequestParams } from "@/constants";
import LayoutDefault from "@/layouts/LayoutDefault";
import { fetchPaginatedData } from "@/utils/helpers";
import { PageContainer, ProForm } from "@ant-design/pro-components";
import { message, Spin } from "antd";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { Asu, CastIron, PaginatedResponse, RequestDto, RequestFormDto } from "typings";

const columns: ProColumnsValue<Asu>[] = [
  {
    title: 'Данные от',
    dataIndex: 'startedAt',
    sorter: (a, b) => (dayjs(a.startedAt).isAfter(b.startedAt) ? -1 : 1),
    sortDirections: ["ascend"]
  },
  {
    title: 'Расход горячего дутья, м3/ч',
    renderText(_, record: Asu) {
      return record.hotBlastRashod?.toFixed(0) ?? '-';
    },
    value: 'hotBlastRashod'
  },
  {
    title: 'Температура горячего дутья',
    renderText(_, record: Asu) {
      return record.hotBlastTemp?.toFixed(3) ?? '-';
    },
    value: 'hotBlastTemp'
  },
  {
    title: 'Содержание кислорода в дутье',
    renderText(_, record: Asu) {
      return record.hotBlastO2?.toFixed(3) ?? '-';
    },
    value: 'hotBlastO2'
  },
  {
    title: 'Расход пара на увлажнение',
    renderText(_, record: Asu) {
      return record.hotBlastSteamFlow?.toFixed(3) ?? '-';
    },
    value: 'hotBlastSteamFlow'
  },
  {
    title: 'Давление горячего дутья',
    renderText(_, record: Asu) {
      return record.hotBlastPres?.toFixed(3) ?? '-';
    },
    value: 'hotBlastPres'
  },
  {
    title: 'Расход природного газа',
    renderText(_, record: Asu) {
      return record.naturalGasFlow?.toFixed(3) ?? '-';
    },
    value: 'naturalGasFlow'
  },
  {
    title: 'Перепад давлений общий',
    renderText(_, record: Asu) {
      return record.commonPresDiff?.toFixed(3) ?? '-';
    },
    value: 'commonPresDiff'
  },
  {
    title: 'Температура колошникового газа 1',
    renderText(_, record: Asu) {
      return record.coulterGas1Temp?.toFixed(3) ?? '-';
    },
    value: 'coulterGas1Temp'
  },
  {
    title: 'Температура колошникового газа 2',
    renderText(_, record: Asu) {
      return record.coulterGas2Temp?.toFixed(3) ?? '-';
    },
    value: 'coulterGas2Temp'
  },
  {
    title: 'Температура колошникового газа 3',
    renderText(_, record: Asu) {
      return record.coulterGas3Temp?.toFixed(3) ?? '-';
    },
    value: 'coulterGas3Temp'
  },
  {
    title: 'Температура колошникового газа 4',
    renderText(_, record: Asu) {
      return record.coulterGas4Temp?.toFixed(3) ?? '-';
    },
    value: 'coulterGas4Temp'
  },
  {
    title: 'Содержание CO в колошниковом газе',
    renderText(_, record: Asu) {
      return record.coulterGasCO?.toFixed(3) ?? '-';
    },
    value: 'coulterGasCO'
  },
  {
    title: 'Содержание CO2 в колошниковом газе',
    renderText(_, record: Asu) {
      return record.coulterGasCO2?.toFixed(3) ?? '-';
    },
    value: 'coulterGasCO2'
  },
  {
    title: 'Содержание H2 в колошниковом газе',
    renderText(_, record: Asu) {
      return record.coulterGasH2?.toFixed(3) ?? '-';
    },
    value: 'coulterGasH2'
  },
  {
    title: 'Давление колошникового газа',
    renderText(_, record: Asu) {
      return record.coulterGasPres?.toFixed(3) ?? '-';
    },
    value: 'coulterGasPres'
  },
  {
    title: 'Выход колошникового газа',
    renderText(_, record: Asu) {
      return record.coulterGasOutput?.toFixed(3) ?? '-';
    },
    value: 'coulterGasOutput'
  },

  {
    title: 'Уровень засыпи (запад)',
    renderText(_, record: Asu) {
      return record.fillLevelWest?.toFixed(3) ?? '-';
    },
    value: 'fillLevelWest'
  },
  {
    title: 'Уровень засыпи (восток)',
    renderText(_, record: Asu) {
      return record.fillLevelEast?.toFixed(3) ?? '-';
    },
    value: 'fillLevelEast'
  },
  {
    title: 'Температура периферийных газов 1',
    renderText(_, record: Asu) {
      return record.peripheralGas1Temp?.toFixed(3) ?? '-';
    },
    value: 'peripheralGas1Temp'
  },
  {
    title: 'Температура периферийных газов 2',
    renderText(_, record: Asu) {
      return record.peripheralGas2Temp?.toFixed(3) ?? '-';
    },
    value: 'peripheralGas2Temp'
  },
  {
    title: 'Температура периферийных газов 3',
    renderText(_, record: Asu) {
      return record.peripheralGas3Temp?.toFixed(3) ?? '-';
    },
    value: 'peripheralGas3Temp'
  },
  {
    title: 'Температура периферийных газов 4',
    renderText(_, record: Asu) {
      return record.peripheralGas4Temp?.toFixed(3) ?? '-';
    },
    value: 'peripheralGas4Temp'
  },
  {
    title: 'Температура периферийных газов 5',
    renderText(_, record: Asu) {
      return record.peripheralGas5Temp?.toFixed(3) ?? '-';
    },
    value: 'peripheralGas5Temp'
  },
  {
    title: 'Температура периферийных газов 6',
    renderText(_, record: Asu) {
      return record.peripheralGas6Temp?.toFixed(3) ?? '-';
    },
    value: 'peripheralGas6Temp'
  }
];

export default () => {

  const [formRef] = ProForm.useForm<RequestDto>();

  const [responseData, setResponseData] =
    useState<PaginatedResponse<Asu> | null>(null);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [offset, setOffset] = useState<number>(0);
  const [pageSize, setPageSize] = useState<number>(50);

  useEffect(() => {
    formRef.setFieldsValue(defaultRequestParams);
    onFormFinish(defaultRequestParams)

  }, []);

  useEffect(() => {
    setIsLoading(responseData === null || responseData === undefined);
  }, [responseData]);

  const onFormFinish = (data: RequestFormDto) => {
    const requestData: RequestDto = { ...data }

    requestData.offset = offset;
    requestData.count = pageSize;
    requestData.from = data.dateRange[0].format("YYYY-MM-DD");
    requestData.to = data.dateRange[1].format("YYYY-MM-DD");

    fetchPaginatedData<Asu>("GetASU", requestData)
      .then(setResponseData)
      .catch(() => message.error('request failed, try again later'));
  };

  return (
    <LayoutDefault>
      <PageContainer
        title="Параметры АСУ ТП"
        style={{
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
          flexDirection: 'column',
        }}
      >
        {isLoading ? (
          <Spin tip="Загрузка..." />
        ) : 
          <PaginatedTable<Asu>
            columns={columns}
            setOffset={setOffset}
            setPageSize={setPageSize}
            responseData={responseData}
            onFormFinish={onFormFinish}
            form={formRef}
            extraGroupingOptions={[
              {
                value: 2,
                label: 'По выпуску'
              }
            ]}
          />
        }
      </PageContainer>
    </LayoutDefault>
  )
}