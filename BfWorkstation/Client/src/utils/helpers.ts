import { request } from '@umijs/max';
import { PaginatedResponse, RequestDto } from 'typings';

export async function fetchPaginatedData<T>(
  methodName: string,
  requestData: RequestDto,
): Promise<PaginatedResponse<T>> {
  return (await request(`/api/Data/${methodName}`, {
    method: 'POST',
    data: requestData,
  })) as PaginatedResponse<T>;
}
