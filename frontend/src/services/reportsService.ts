import { apiClient } from '../lib/api-client'
import type { ApiResponse } from '../types/api'
import type { DailyCollectionReport } from '../types/reports'

export async function getDailyCollection(
  branchId: string,
  date: string,
): Promise<DailyCollectionReport> {
  const res = await apiClient.get<ApiResponse<DailyCollectionReport>>(
    `/branches/${branchId}/collections`,
    { params: { date } },
  )
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to load daily collection report')
  }
  return res.data.data
}
