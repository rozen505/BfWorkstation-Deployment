import PaginatedTable, { ProColumnsValue } from '@/components/PaginatedTable';
import { defaultRequestParams } from '@/constants';
import LayoutDefault from '@/layouts/LayoutDefault';
import { fetchPaginatedData } from '@/utils/helpers';
import { PageContainer, ProForm } from '@ant-design/pro-components';
import { Flex, message, Spin } from 'antd';
import { useEffect, useState } from 'react';
import { PaginatedResponse, RequestDto, RequestFormDto, Slag } from 'typings';

const columns: ProColumnsValue<Slag>[] = [
  {
    title: 'Данные от',
    dataIndex: 'startedAt',
  },
  {
    title: 'Шлак, т',
    value: 'slagWeight',
    renderText(text, record, index, action) {
      return record?.slagWeight?.toFixed(1) ?? "-";
    }
  },
  {
    title: 'S',
    value: 's',
    renderText(text, record, index, action) {
      return record?.s?.toFixed(3) ?? "-";
    },
  },
  {
    title: 'SiO2',
    value: 'siO2',
    renderText(text, record, index, action) {
      return record?.siO2?.toFixed(3) ?? "-";
    },
  },
  {
    title: 'TiO2',
    value: 'tiO2',
    renderText(text, record, index, action) {
      return record?.tiO2?.toFixed(3) ?? "-";
    },
  },
  {
    title: 'Al2O3',
    value: 'al2O3',
    renderText(text, record, index, action) {
      return record?.al2O3?.toFixed(3) ?? "-";
    },
  },
  {
    title: 'CaO',
    value: 'caO',
    renderText(text, record, index, action) {
      return record?.caO?.toFixed(3) ?? "-";
    },
  },
  {
    title: 'FeO',
    value: 'feO',
    renderText(text, record, index, action) {
      return record?.feO?.toFixed(3) ?? "-";
    },
  },
  {
    title: 'K2O',
    value: 'k2O',
    renderText(text, record, index, action) {
      return record?.k2O?.toFixed(3) ?? "-";
    },
  },
  {
    title: 'MgO',
    value: 'mgO',
    renderText(text, record, index, action) {
      return record?.mgO?.toFixed(3) ?? "-";
    },
  },
  {
    title: 'MnO',
    value: 'mnO',
    renderText(text, record, index, action) {
      return record?.mnO?.toFixed(3) ?? "-";
    },
  },
  {
    title: 'NaO',
    value: 'naO',
    renderText(text, record, index, action) {
      return record?.naO?.toFixed(3) ?? "-";
    },
  },
  {
    title: "Основность 1",
    value: "base1",
    renderText(text, record, index, action) {
      return record?.base1?.toFixed(3) ?? "-";
    }
  },
  {
    title: "Основность 2",
    value: "base2",
    renderText(text, record, index, action) {
      return record?.base2?.toFixed(3) ?? "-";
    }
  },
  {
    title: "Основность 3",
    value: "base3",
    renderText(text, record, index, action) {
      return record?.base3?.toFixed(3) ?? "-";
    }
  }
];

export default () => {
  const [formRef] = ProForm.useForm<RequestDto>();

  const [responseData, setResponseData] =
    useState<PaginatedResponse<Slag> | null>(null);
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

    fetchPaginatedData<Slag>('GetSlagChemicals', requestData)
      .then(setResponseData)
      .catch(() => message.error('request failed, try again later'));
  };

  return (
    <LayoutDefault>
      <PageContainer
        title="Химический состав шлака"
        style={{
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
          flexDirection: 'column',
        }}
      >
        {isLoading ? (
          <Spin tip="Загрузка..." />
        ) : (
          <PaginatedTable<Slag>
            columns={columns}
            setOffset={setOffset}
            responseData={responseData}
            setPageSize={setPageSize}
            onFormFinish={onFormFinish}
            form={formRef}
          />
        )}
      </PageContainer>
    </LayoutDefault>
  )
}
