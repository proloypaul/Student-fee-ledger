import { apiClient } from '../lib/api-client'
import type { ApiResponse } from '../types/api'
import type { PagedResult, StudentDetails, StudentListItem } from '../types/students'

export async function getStudents(params: {
  search?: string
  page?: number
  pageSize?: number
}): Promise<PagedResult<StudentListItem>> {
  const res = await apiClient.get<ApiResponse<PagedResult<StudentListItem>>>('/students', {
    params,
  })
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to load students')
  }
  return res.data.data
}

export async function getStudentDetails(studentId: string): Promise<StudentDetails> {
  const res = await apiClient.get<ApiResponse<StudentDetails>>(`/students/${studentId}`)
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to load student details')
  }
  return res.data.data
}
