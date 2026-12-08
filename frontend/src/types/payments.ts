export interface CreatePaymentRequest {
  branchId: string
  amount: number
  receivedAt?: string
  idempotencyKey: string
  paymentMethod?: string
  notes?: string
}

export interface PaymentReceipt {
  paymentId: string
  studentId: string
  enrollmentId: string
  branchId: string
  branchName: string
  receiptNumber: string
  amount: number
  paymentMethod: string
  paidAt: string
  remainingDue: number
}

export interface ReversePaymentRequest {
  reason: string
}

export interface PaymentReversalResult {
  reversalId: string
  paymentId: string
  receiptNumber: string
  amount: number
  reason: string
  reversedAt: string
  newDue: number
}
