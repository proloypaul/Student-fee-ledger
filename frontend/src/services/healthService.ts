import { apiClient } from '../lib/api-client'
import type { ApiResponse, HealthStatusData } from '../types/api'

export async function getSystemHealth(): Promise<HealthStatusData> {
  const response = await apiClient.get<ApiResponse<HealthStatusData>>('/health')
  if (!response.data.success || !response.data.data) {
    throw new Error(response.data.error?.message || 'Failed to fetch health status')
  }
  return response.data.data
}
