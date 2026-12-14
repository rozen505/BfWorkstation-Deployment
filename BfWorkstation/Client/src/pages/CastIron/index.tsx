import PaginatedTable, { ProColumnsValue } from '@/components/PaginatedTable';
import { defaultRequestParams } from '@/constants';
import LayoutDefault from '@/layouts/LayoutDefault';
import { fetchPaginatedData } from '@/utils/helpers';
import { PageContainer, ProColumns, ProForm } from '@ant-design/pro-components';
import { message, Spin } from 'antd';
import dayjs from 'dayjs';
import { useEffect, useState } from 'react';
import { CastIron, PaginatedResponse, RequestDto, RequestFormDto } from 'typings';

const columns: ProColumnsValue<CastIron>[] = [
  {
    title: 'Данные от',
    dataIndex: 'startedAt',
    sorter: (a, b) => (dayjs(a.startedAt).isAfter(b.startedAt) ? -1 : 1),
    sortDirections: ['ascend']
  },
  {
    title: 'Si',
    renderText(_, record, index, action) {
      return record.si?.toFixed(2) ?? '-';
    },
    value: 'si'
  },
  {
    title: 'Mn',
    renderText(_, record, index, action) {
      return record.mn?.toFixed(2) ?? '-';
    },
    value: 'mn'
  },
  {
    title: 'S',
    renderText(_, record, index, action) {
      return record.s?.toFixed(3) ?? '-';
    },
    value: 's'
  },
  {
    title: 'P',
    renderText(_, record, index, action) {
      return record.p?.toFixed(3) ?? '-';
    },
    value: 'p'
  },
  {
    title: 'C',
    renderText(_, record, index, action) {
      return record.c?.toFixed(2) ?? '-';
    },
    value: 'c'
  },
  {
    title: 'Cr',
    renderText(_, record, index, action) {
      return record.cr?.toFixed(3) ?? '-';
    },
    value: 'cr'
  },
  {
    title: 'Ti',
    renderText(_, record, index, action) {
      return record.ti?.toFixed(3) ?? '-';
    },
    value: 'ti'
  },
  {
    title: 'V',
    renderText(_, record, index, action) {
      return record.v?.toFixed(3) ?? '-';
    },
    value: 'v'
  },
  {
    title: 'Ni',
    renderText(_, record, index, action) {
      return record.ni?.toFixed(3) ?? '-';
    },
    value: 'ni'
  },
  {
    title: 'Cu',
    renderText(_, record, index, action) {
      return record.cu?.toFixed(3) ?? '-';
    },
    value: 'cu'
  },
  {
    title: 'Чугун, т',
    renderText(_, record, index, action) {
      return record.chugunWeight?.toFixed(1) ?? '-';
    },
    value: 'chugunWeight'
  }
];

export default () => {
  const [formRef] = ProForm.useForm<RequestDto>();

  const [responseData, setResponseData] =
    useState<PaginatedResponse<CastIron> | null>(null);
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
    console.log(data)

    const requestData: RequestDto = { ...data }

    requestData.offset = offset;
    requestData.count = pageSize;
    requestData.from = data.dateRange[0].format("YYYY-MM-DD");
    requestData.to = data.dateRange[1].format("YYYY-MM-DD");

    fetchPaginatedData<CastIron>("GetCastIronChemicals", requestData)
      .then(setResponseData)
      .catch(() => message.error('request failed, try again later'));
  };

  return (
    <LayoutDefault>
      <PageContainer
        title="Химический состав чугуна"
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
          <PaginatedTable<CastIron>
            columns={columns}
            setOffset={setOffset}
            setPageSize={setPageSize}
            responseData={responseData}
            onFormFinish={onFormFinish}
            form={formRef}
          />
        )}
      </PageContainer>
    </LayoutDefault>
  )
}
