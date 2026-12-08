import { useQuery } from '@tanstack/react-query'
import { getStudentDetails, getStudents } from '../../../services/studentsService'

export function useStudents(search: string, page: number, pageSize = 10) {
  return useQuery({
    queryKey: ['students', { search, page, pageSize }],
    queryFn: () => getStudents({ search: search || undefined, page, pageSize }),
  })
}

export function useStudentDetails(studentId: string) {
  return useQuery({
    queryKey: ['student-details', studentId],
    queryFn: () => getStudentDetails(studentId),
    enabled: Boolean(studentId),
  })
}
