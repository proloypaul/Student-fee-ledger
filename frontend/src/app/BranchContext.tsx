import { createContext, useContext, useEffect, useState, type ReactNode } from 'react'
import { useBranches } from '../features/admin/hooks/useAdminQueries'
import type { Branch } from '../types/admin'

interface BranchContextValue {
  branches: Branch[]
  selectedBranchId: string
  selectedBranch: Branch | undefined
  setSelectedBranchId: (id: string) => void
  isLoading: boolean
}

const BranchContext = createContext<BranchContextValue | undefined>(undefined)
const STORAGE_KEY = 'sfl_selected_branch_id'

export function BranchProvider({ children }: { children: ReactNode }) {
  const branchesQuery = useBranches()
  const [selectedBranchId, setSelectedBranchIdState] = useState<string>(
    () => localStorage.getItem(STORAGE_KEY) || '',
  )

  const branches = branchesQuery.data ?? []

  useEffect(() => {
    if (branches.length > 0 && !branches.some((b) => b.branchId === selectedBranchId)) {
      const firstId = branches[0].branchId
      setSelectedBranchIdState(firstId)
      localStorage.setItem(STORAGE_KEY, firstId)
    }
  }, [branches, selectedBranchId])

  const setSelectedBranchId = (id: string) => {
    setSelectedBranchIdState(id)
    localStorage.setItem(STORAGE_KEY, id)
  }

  const selectedBranch = branches.find((b) => b.branchId === selectedBranchId)

  return (
    <BranchContext.Provider
      value={{
        branches,
        selectedBranchId,
        selectedBranch,
        setSelectedBranchId,
        isLoading: branchesQuery.isLoading,
      }}
    >
      {children}
    </BranchContext.Provider>
  )
}

export function useBranchContext() {
  const ctx = useContext(BranchContext)
  if (!ctx) {
    throw new Error('useBranchContext must be used within BranchProvider')
  }
  return ctx
}
