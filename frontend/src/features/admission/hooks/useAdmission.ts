import { useMutation } from '@tanstack/react-query'
import { admitStudent } from '../../../services/admissionService'

export function useAdmitStudent() {
  return useMutation({
    mutationFn: admitStudent,
  })
}
