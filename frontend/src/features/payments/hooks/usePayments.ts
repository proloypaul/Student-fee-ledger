import { useMutation, useQueryClient } from '@tanstack/react-query'
import { createPayment } from '../../../services/paymentService'
import type { CreatePaymentRequest } from '../../../types/payments'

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
