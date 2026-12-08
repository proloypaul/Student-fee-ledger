import { apiClient } from '../lib/api-client'
import type { ApiResponse } from '../types/api'
import type { AdmitStudentRequest, AdmitStudentResponse } from '../types/admission'

export async function admitStudent(payload: AdmitStudentRequest): Promise<AdmitStudentResponse> {
  const res = await apiClient.post<ApiResponse<AdmitStudentResponse>>('/students', payload)
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to admit student')
  }
  return res.data.data
}
