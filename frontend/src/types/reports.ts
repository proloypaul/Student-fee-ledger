export interface DailyCollectionPayment {
  paymentId: string
  receiptNumber: string
  studentName: string
  studentCode: string
  amount: number
  paymentMethod: string
  receivedAt: string
}

export interface DailyCollectionReversal {
  reversalId: string
  paymentId: string
  receiptNumber: string
  studentName: string
  studentCode: string
  amount: number
  reason: string
  reversedAt: string
}

export interface DailyCollectionReport {
  branchId: string
  branchName: string
  date: string
  totalPayments: number
  totalReversals: number
  netCollection: number
  payments: DailyCollectionPayment[]
  reversals: DailyCollectionReversal[]
}

export interface BranchDueProgram {
  programId: string
  programName: string
  studentCount: number
  totalDue: number
}

export interface BranchDueReport {
  branchId: string
  branchName: string
  totalStudents: number
  totalDue: number
  programs: BranchDueProgram[]
}
