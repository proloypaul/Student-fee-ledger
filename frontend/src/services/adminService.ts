import { apiClient } from '../lib/api-client'
import type { ApiResponse } from '../types/api'
import type {
  Branch,
  Course,
  CreateBranchRequest,
  CreateProgramRequest,
  Program,
  UpdateCourseFeeRequest,
} from '../types/admin'

export async function getBranches(): Promise<Branch[]> {
  const res = await apiClient.get<ApiResponse<Branch[]>>('/branches')
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to load branches')
  }
  return res.data.data
}

export async function createBranch(payload: CreateBranchRequest): Promise<Branch> {
  const res = await apiClient.post<ApiResponse<Branch>>('/branches', payload)
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to create branch')
  }
  return res.data.data
}

export async function getPrograms(): Promise<Program[]> {
  const res = await apiClient.get<ApiResponse<Program[]>>('/programs')
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to load programs')
  }
  return res.data.data
}

export async function createProgram(payload: CreateProgramRequest): Promise<Program> {
  const res = await apiClient.post<ApiResponse<Program>>('/programs', payload)
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to create program')
  }
  return res.data.data
}

export async function getCourses(): Promise<Course[]> {
  const res = await apiClient.get<ApiResponse<Course[]>>('/courses')
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to load courses')
  }
  return res.data.data
}

export async function updateCourseFee(courseId: string, payload: UpdateCourseFeeRequest): Promise<Course> {
  const res = await apiClient.patch<ApiResponse<Course>>(`/courses/${courseId}`, payload)
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to update course fee')
  }
  return res.data.data
}
