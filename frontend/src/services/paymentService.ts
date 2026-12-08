import { apiClient } from '../lib/api-client'
import type { ApiResponse } from '../types/api'
import type {
  CreatePaymentRequest,
  PaymentReceipt,
  PaymentReversalResult,
  ReversePaymentRequest,
} from '../types/payments'

export async function createPayment(
  studentId: string,
  payload: CreatePaymentRequest,
): Promise<PaymentReceipt> {
  const res = await apiClient.post<ApiResponse<PaymentReceipt>>(
    `/students/${studentId}/payments`,
    payload,
  )
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to process payment')
  }
  return res.data.data
}

export async function reversePayment(
  paymentId: string,
  payload: ReversePaymentRequest,
): Promise<PaymentReversalResult> {
  const res = await apiClient.post<ApiResponse<PaymentReversalResult>>(
    `/payments/${paymentId}/reversal`,
    payload,
  )
  if (!res.data.success || !res.data.data) {
    throw new Error(res.data.error?.message || 'Failed to reverse payment')
  }
  return res.data.data
}
