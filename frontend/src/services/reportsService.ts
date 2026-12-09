import { apiClient } from '../lib/api-client'
import type { ApiResponse } from '../types/api'
import type { BranchDueReport, DailyCollectionReport } from '../types/reports'

export async function getBranchDueReport(branchId: string): Promise<BranchDueReport> {
  const res = await apiClient.get<ApiResponse<BranchDueReport>>(
    `/branches/${branchId}/due-report`,
  )
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to load branch due report')
  }
  return res.data.data
}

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
