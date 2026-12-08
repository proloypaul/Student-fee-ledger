import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import {
  createBranch,
  createProgram,
  getBranches,
  getCourses,
  getPrograms,
  updateCourseFee,
} from '../../../services/adminService'

export const adminKeys = {
  branches: ['branches'] as const,
  programs: ['programs'] as const,
  courses: ['courses'] as const,
}

export function useBranches() {
  return useQuery({
    queryKey: adminKeys.branches,
    queryFn: getBranches,
  })
}

export function useCreateBranch() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: createBranch,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: adminKeys.branches })
    },
  })
}

export function usePrograms() {
  return useQuery({
    queryKey: adminKeys.programs,
    queryFn: getPrograms,
  })
}

export function useCreateProgram() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: createProgram,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: adminKeys.programs })
      queryClient.invalidateQueries({ queryKey: adminKeys.courses })
    },
  })
}

export function useCourses() {
  return useQuery({
    queryKey: adminKeys.courses,
    queryFn: getCourses,
  })
}

export function useUpdateCourseFee() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ courseId, fee }: { courseId: string; fee: number }) =>
      updateCourseFee(courseId, { fee }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: adminKeys.courses })
      queryClient.invalidateQueries({ queryKey: adminKeys.programs })
    },
  })
}
