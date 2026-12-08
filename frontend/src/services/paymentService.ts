import { apiClient } from '../lib/api-client'
import type { ApiResponse } from '../types/api'
import type { CreatePaymentRequest, PaymentReceipt } from '../types/payments'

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
