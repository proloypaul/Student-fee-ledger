import { useMutation, useQueryClient } from '@tanstack/react-query'
import { createPayment, reversePayment } from '../../../services/paymentService'
import type { CreatePaymentRequest, ReversePaymentRequest } from '../../../types/payments'

export function useCreatePayment(studentId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (payload: CreatePaymentRequest) => createPayment(studentId, payload),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['student-details', studentId] })
      queryClient.invalidateQueries({ queryKey: ['students'] })
    },
  })
}

export function useReversePayment(studentId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({ paymentId, payload }: { paymentId: string; payload: ReversePaymentRequest }) =>
      reversePayment(paymentId, payload),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['student-details', studentId] })
      queryClient.invalidateQueries({ queryKey: ['students'] })
    },
  })
}
