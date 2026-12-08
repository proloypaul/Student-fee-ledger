export interface Branch {
  branchId: string
  code: string
  name: string
  address?: string | null
  isActive: boolean
  createdAt: string
  updatedAt?: string | null
}

export interface CreateBranchRequest {
  code: string
  name: string
  address?: string
}

export interface Course {
  courseId: string
  code: string
  name: string
  fee: number
  isActive: boolean
  createdAt: string
  updatedAt?: string | null
}

export interface CreateProgramCourseRequest {
  name: string
  fee: number
}

export interface CreateProgramRequest {
  name: string
  description?: string
  startDate?: string
  endDate?: string
  courses: CreateProgramCourseRequest[]
}

export interface Program {
  programId: string
  name: string
  description?: string | null
  startDate: string
  endDate?: string | null
  isActive: boolean
  createdAt: string
  courses: Course[]
}

export interface UpdateCourseFeeRequest {
  fee: number
}
