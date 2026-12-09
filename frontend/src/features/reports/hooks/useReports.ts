import { useQuery } from '@tanstack/react-query'
import { getBranchDueReport, getDailyCollection } from '../../../services/reportsService'

export function useBranchDueReport(branchId: string) {
  return useQuery({
    queryKey: ['branch-due-report', branchId],
    queryFn: () => getBranchDueReport(branchId),
    enabled: Boolean(branchId),
  })
}

export function useDailyCollection(branchId: string, date: string) {
  return useQuery({
    queryKey: ['daily-collection', branchId, date],
    queryFn: () => getDailyCollection(branchId, date),
    enabled: Boolean(branchId && date),
  })
}
