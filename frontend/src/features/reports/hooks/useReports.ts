import { useQuery } from '@tanstack/react-query'
import { getDailyCollection } from '../../../services/reportsService'

export function useDailyCollection(branchId: string, date: string) {
  return useQuery({
    queryKey: ['daily-collection', branchId, date],
    queryFn: () => getDailyCollection(branchId, date),
    enabled: Boolean(branchId && date),
  })
}
