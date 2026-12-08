import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useBranches, useCreateBranch } from '../hooks/useAdminQueries'
import { LoadingSpinner } from '../../../components/LoadingSpinner'
import { ErrorAlert } from '../../../components/ErrorAlert'

const branchSchema = z.object({
  code: z.string().regex(/^\d{2}$/, 'Branch code must be exactly 2 digits (e.g., 01)'),
  name: z.string().min(1, 'Branch name is required'),
  address: z.string().optional(),
})

type BranchFormValues = z.infer<typeof branchSchema>

export function BranchManagementSection() {
  const branchesQuery = useBranches()
  const createBranchMutation = useCreateBranch()

  const form = useForm<BranchFormValues>({
    resolver: zodResolver(branchSchema),
    defaultValues: { code: '', name: '', address: '' },
  })

  const onSubmit = (data: BranchFormValues) => {
    createBranchMutation.mutate(data, {
      onSuccess: () => form.reset(),
    })
  }

  return (
    <div className="grid gap-6 lg:grid-cols-3">
      <form
        onSubmit={form.handleSubmit(onSubmit)}
        className="space-y-4 rounded-xl border border-slate-200 bg-white p-5 shadow-xs"
      >
        <h2 className="font-semibold">Create Branch</h2>
        {createBranchMutation.isError && (
          <ErrorAlert message={createBranchMutation.error.message} />
        )}
        <div>
          <label className="block text-sm font-medium text-slate-700">Branch Code (2 digits)</label>
          <input
            {...form.register('code')}
            placeholder="01"
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
          {form.formState.errors.code && (
            <p className="mt-1 text-xs text-red-600">{form.formState.errors.code.message}</p>
          )}
        </div>
        <div>
          <label className="block text-sm font-medium text-slate-700">Branch Name</label>
          <input
            {...form.register('name')}
            placeholder="Dhaka Main"
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
          {form.formState.errors.name && (
            <p className="mt-1 text-xs text-red-600">{form.formState.errors.name.message}</p>
          )}
        </div>
        <div>
          <label className="block text-sm font-medium text-slate-700">Address (optional)</label>
          <input
            {...form.register('address')}
            placeholder="Dhanmondi, Dhaka"
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
        </div>
        <button
          type="submit"
          disabled={createBranchMutation.isPending}
          className="w-full rounded-lg bg-slate-900 px-4 py-2 text-sm font-medium text-white hover:bg-slate-800 disabled:opacity-50"
        >
          {createBranchMutation.isPending ? 'Creating...' : 'Create Branch'}
        </button>
      </form>

      <div className="lg:col-span-2 rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
        <h2 className="mb-4 font-semibold">Branches</h2>
        {branchesQuery.isLoading && <LoadingSpinner />}
        {branchesQuery.isError && <ErrorAlert message={branchesQuery.error.message} />}
        {branchesQuery.data && (
          <div className="divide-y divide-slate-100">
            {branchesQuery.data.length === 0 && (
              <p className="text-sm text-slate-500">No branches created yet.</p>
            )}
            {branchesQuery.data.map((b) => (
              <div key={b.branchId} className="flex items-center justify-between py-3">
                <div>
                  <p className="font-medium">{b.name}</p>
                  {b.address && <p className="text-xs text-slate-500">{b.address}</p>}
                </div>
                <span className="rounded-md bg-slate-100 px-2.5 py-1 font-mono text-xs font-semibold">
                  Code: {b.code}
                </span>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  )
}
