export interface AdmitStudentRequest {
  name: string
  mobile: string
  programId: string
  branchId: string
  courseIds: string[]
  discountPercent: number
  email?: string
  idempotencyKey?: string
}

export interface EnrollmentCourseBreakdown {
  courseId: string
  courseName: string
  originalFee: number
  discountAmount: number
  payableAmount: number
}

export interface AdmitStudentResponse {
  studentId: string
  studentCode: string
  name: string
  mobile: string
  enrollmentId: string
  branchId: string
  programId: string
  totalFee: number
  discountPercent: number
  discountAmount: number
  totalPayable: number
  enrolledAt: string
  courses: EnrollmentCourseBreakdown[]
}
