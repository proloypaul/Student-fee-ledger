export interface StudentListItem {
  studentId: string
  studentCode: string
  name: string
  mobile: string
  programName: string
  totalPayable: number
  totalPaid: number
  totalDue: number
}

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export interface FinancialSummary {
  totalFee: number
  discountPercent: number
  discount: number
  totalPayable: number
  totalPaid: number
  totalDue: number
}

export interface StudentCourseLedger {
  courseId: string
  courseName: string
  originalFee: number
  discountAmount: number
  payableAmount: number
}

export interface StudentPaymentHistory {
  paymentId: string
  receiptNumber: string
  amount: number
  paymentMethod: string
  paidAt: string
  isReversed: boolean
  notes?: string | null
}

export interface StudentReversalHistory {
  reversalId: string
  paymentId: string
  receiptNumber: string
  amount: number
  reason: string
  reversedAt: string
  reversedBy?: string | null
}

export interface StudentDetails {
  studentId: string
  studentCode: string
  name: string
  mobile: string
  email?: string | null
  branchName: string
  branchCode: string
  programName: string
  enrolledAt: string
  financialSummary: FinancialSummary
  courses: StudentCourseLedger[]
  payments: StudentPaymentHistory[]
  reversals: StudentReversalHistory[]
}
