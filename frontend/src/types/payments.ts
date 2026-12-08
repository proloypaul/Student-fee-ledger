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
