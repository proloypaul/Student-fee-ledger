import { useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useFieldArray, useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { Link } from 'react-router-dom'
import { ArrowLeft, Building2, BookOpen, GraduationCap, Plus, Trash2 } from 'lucide-react'
import {
  createBranch,
  createProgram,
  getBranches,
  getCourses,
  getPrograms,
  updateCourseFee,
} from '../../services/adminService'
import { LoadingSpinner } from '../../components/LoadingSpinner'
import { ErrorAlert } from '../../components/ErrorAlert'

const branchSchema = z.object({
  code: z.string().regex(/^\d{2}$/, 'Branch code must be exactly 2 digits (e.g., 01)'),
  name: z.string().min(1, 'Branch name is required'),
  address: z.string().optional(),
})

type BranchFormValues = z.infer<typeof branchSchema>

const programSchema = z.object({
  name: z.string().min(1, 'Program name is required'),
  description: z.string().optional(),
  courses: z
    .array(
      z.object({
        name: z.string().min(1, 'Course name is required'),
        fee: z.number().int().min(0, 'Fee must be non-negative'),
      }),
    )
    .min(1, 'At least one course is required'),
})

type ProgramFormValues = z.infer<typeof programSchema>

export function AdminSetupPage() {
  const [activeTab, setActiveTab] = useState<'branches' | 'programs' | 'courses'>('branches')
  const [editingCourseId, setEditingCourseId] = useState<string | null>(null)
  const [editingFee, setEditingFee] = useState<string>('')
  const queryClient = useQueryClient()

  const branchesQuery = useQuery({ queryKey: ['branches'], queryFn: getBranches })
  const programsQuery = useQuery({ queryKey: ['programs'], queryFn: getPrograms })
  const coursesQuery = useQuery({ queryKey: ['courses'], queryFn: getCourses })

  const branchForm = useForm<BranchFormValues>({
    resolver: zodResolver(branchSchema),
    defaultValues: { code: '', name: '', address: '' },
  })

  const programForm = useForm<ProgramFormValues>({
    resolver: zodResolver(programSchema),
    defaultValues: { name: '', description: '', courses: [{ name: '', fee: 0 }] },
  })

  const { fields, append, remove } = useFieldArray({
    control: programForm.control,
    name: 'courses',
  })

  const createBranchMutation = useMutation({
    mutationFn: createBranch,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['branches'] })
      branchForm.reset()
    },
  })

  const createProgramMutation = useMutation({
    mutationFn: createProgram,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['programs'] })
      queryClient.invalidateQueries({ queryKey: ['courses'] })
      programForm.reset({ name: '', description: '', courses: [{ name: '', fee: 0 }] })
    },
  })

  const updateFeeMutation = useMutation({
    mutationFn: ({ courseId, fee }: { courseId: string; fee: number }) =>
      updateCourseFee(courseId, { fee }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['courses'] })
      queryClient.invalidateQueries({ queryKey: ['programs'] })
      setEditingCourseId(null)
    },
  })

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-6xl items-center justify-between px-6 py-4">
          <div className="flex items-center gap-3">
            <Link to="/" className="rounded-lg p-1.5 text-slate-600 hover:bg-slate-100">
              <ArrowLeft className="h-5 w-5" />
            </Link>
            <div>
              <h1 className="text-lg font-semibold">Admin Setup</h1>
              <p className="text-xs text-slate-500">Branches, Programs &amp; Course Fees</p>
            </div>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-6xl space-y-6 px-6 py-8">
        <div className="flex gap-2 border-b border-slate-200">
          <button
            type="button"
            onClick={() => setActiveTab('branches')}
            className={`flex items-center gap-2 border-b-2 px-4 py-2.5 text-sm font-medium ${
              activeTab === 'branches'
                ? 'border-slate-900 text-slate-900'
                : 'border-transparent text-slate-500 hover:text-slate-700'
            }`}
          >
            <Building2 className="h-4 w-4" /> Branches
          </button>
          <button
            type="button"
            onClick={() => setActiveTab('programs')}
            className={`flex items-center gap-2 border-b-2 px-4 py-2.5 text-sm font-medium ${
              activeTab === 'programs'
                ? 'border-slate-900 text-slate-900'
                : 'border-transparent text-slate-500 hover:text-slate-700'
            }`}
          >
            <GraduationCap className="h-4 w-4" /> Programs
          </button>
          <button
            type="button"
            onClick={() => setActiveTab('courses')}
            className={`flex items-center gap-2 border-b-2 px-4 py-2.5 text-sm font-medium ${
              activeTab === 'courses'
                ? 'border-slate-900 text-slate-900'
                : 'border-transparent text-slate-500 hover:text-slate-700'
            }`}
          >
            <BookOpen className="h-4 w-4" /> Course Fees
          </button>
        </div>

        {activeTab === 'branches' && (
          <div className="grid gap-6 lg:grid-cols-3">
            <form
              onSubmit={branchForm.handleSubmit((data) => createBranchMutation.mutate(data))}
              className="space-y-4 rounded-xl border border-slate-200 bg-white p-5 shadow-xs"
            >
              <h2 className="font-semibold">Create Branch</h2>
              {createBranchMutation.isError && (
                <ErrorAlert message={createBranchMutation.error.message} />
              )}
              <div>
                <label className="block text-sm font-medium text-slate-700">Branch Code (2 digits)</label>
                <input
                  {...branchForm.register('code')}
                  placeholder="01"
                  className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
                />
                {branchForm.formState.errors.code && (
                  <p className="mt-1 text-xs text-red-600">{branchForm.formState.errors.code.message}</p>
                )}
              </div>
              <div>
                <label className="block text-sm font-medium text-slate-700">Branch Name</label>
                <input
                  {...branchForm.register('name')}
                  placeholder="Dhaka Main"
                  className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
                />
                {branchForm.formState.errors.name && (
                  <p className="mt-1 text-xs text-red-600">{branchForm.formState.errors.name.message}</p>
                )}
              </div>
              <div>
                <label className="block text-sm font-medium text-slate-700">Address (optional)</label>
                <input
                  {...branchForm.register('address')}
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
        )}

        {activeTab === 'programs' && (
          <div className="grid gap-6 lg:grid-cols-3">
            <form
              onSubmit={programForm.handleSubmit((data) => createProgramMutation.mutate(data))}
              className="space-y-4 rounded-xl border border-slate-200 bg-white p-5 shadow-xs"
            >
              <h2 className="font-semibold">Create Program</h2>
              {createProgramMutation.isError && (
                <ErrorAlert message={createProgramMutation.error.message} />
              )}
              <div>
                <label className="block text-sm font-medium text-slate-700">Program Name</label>
                <input
                  {...programForm.register('name')}
                  placeholder="Web Development - Spring 2027"
                  className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
                />
                {programForm.formState.errors.name && (
                  <p className="mt-1 text-xs text-red-600">{programForm.formState.errors.name.message}</p>
                )}
              </div>
              <div>
                <label className="block text-sm font-medium text-slate-700">Description</label>
                <input
                  {...programForm.register('description')}
                  placeholder="Full-stack bootcamp"
                  className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
                />
              </div>

              <div className="space-y-2">
                <div className="flex items-center justify-between">
                  <label className="text-sm font-medium text-slate-700">Courses</label>
                  <button
                    type="button"
                    onClick={() => append({ name: '', fee: 0 })}
                    className="inline-flex items-center gap-1 text-xs font-medium text-slate-700 hover:text-slate-900"
                  >
                    <Plus className="h-3.5 w-3.5" /> Add Course
                  </button>
                </div>
                {fields.map((field, index) => (
                  <div key={field.id} className="flex items-start gap-2">
                    <input
                      {...programForm.register(`courses.${index}.name`)}
                      placeholder="Course name"
                      className="w-full rounded-lg border border-slate-300 px-2.5 py-1.5 text-sm"
                    />
                    <input
                      type="number"
                      {...programForm.register(`courses.${index}.fee`, { valueAsNumber: true })}
                      placeholder="Fee"
                      className="w-28 rounded-lg border border-slate-300 px-2.5 py-1.5 text-sm"
                    />
                    {fields.length > 1 && (
                      <button
                        type="button"
                        onClick={() => remove(index)}
                        className="p-1.5 text-slate-400 hover:text-red-600"
                        aria-label="Remove course"
                      >
                        <Trash2 className="h-4 w-4" />
                      </button>
                    )}
                  </div>
                ))}
              </div>

              <button
                type="submit"
                disabled={createProgramMutation.isPending}
                className="w-full rounded-lg bg-slate-900 px-4 py-2 text-sm font-medium text-white hover:bg-slate-800 disabled:opacity-50"
              >
                {createProgramMutation.isPending ? 'Creating...' : 'Create Program'}
              </button>
            </form>

            <div className="lg:col-span-2 rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
              <h2 className="mb-4 font-semibold">Programs</h2>
              {programsQuery.isLoading && <LoadingSpinner />}
              {programsQuery.isError && <ErrorAlert message={programsQuery.error.message} />}
              {programsQuery.data && (
                <div className="space-y-4">
                  {programsQuery.data.length === 0 && (
                    <p className="text-sm text-slate-500">No programs created yet.</p>
                  )}
                  {programsQuery.data.map((p) => (
                    <div key={p.programId} className="rounded-lg border border-slate-200 p-4">
                      <h3 className="font-semibold">{p.name}</h3>
                      {p.description && <p className="text-xs text-slate-500">{p.description}</p>}
                      <div className="mt-3 flex flex-wrap gap-2">
                        {p.courses.map((c) => (
                          <span
                            key={c.courseId}
                            className="rounded-md bg-slate-100 px-2.5 py-1 text-xs font-medium text-slate-700"
                          >
                            {c.name}: ৳{c.fee.toLocaleString()}
                          </span>
                        ))}
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>
        )}

        {activeTab === 'courses' && (
          <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
            <h2 className="mb-4 font-semibold">Course Fee Management</h2>
            {updateFeeMutation.isError && <ErrorAlert message={updateFeeMutation.error.message} />}
            {coursesQuery.isLoading && <LoadingSpinner />}
            {coursesQuery.isError && <ErrorAlert message={coursesQuery.error.message} />}
            {coursesQuery.data && (
              <div className="divide-y divide-slate-100">
                {coursesQuery.data.length === 0 && (
                  <p className="text-sm text-slate-500">No courses available.</p>
                )}
                {coursesQuery.data.map((c) => (
                  <div key={c.courseId} className="flex items-center justify-between py-3">
                    <div>
                      <p className="font-medium">{c.name}</p>
                      <p className="text-xs text-slate-500">{c.code}</p>
                    </div>
                    {editingCourseId === c.courseId ? (
                      <div className="flex items-center gap-2">
                        <input
                          type="number"
                          value={editingFee}
                          onChange={(e) => setEditingFee(e.target.value)}
                          className="w-28 rounded-lg border border-slate-300 px-2.5 py-1 text-sm"
                        />
                        <button
                          type="button"
                          onClick={() =>
                            updateFeeMutation.mutate({
                              courseId: c.courseId,
                              fee: Number(editingFee),
                            })
                          }
                          className="rounded-lg bg-slate-900 px-3 py-1 text-xs font-medium text-white"
                        >
                          Save
                        </button>
                        <button
                          type="button"
                          onClick={() => setEditingCourseId(null)}
                          className="rounded-lg border border-slate-300 px-3 py-1 text-xs font-medium"
                        >
                          Cancel
                        </button>
                      </div>
                    ) : (
                      <div className="flex items-center gap-3">
                        <span className="font-mono text-sm font-semibold">৳{c.fee.toLocaleString()}</span>
                        <button
                          type="button"
                          onClick={() => {
                            setEditingCourseId(c.courseId)
                            setEditingFee(String(c.fee))
                          }}
                          className="rounded-lg border border-slate-300 px-3 py-1 text-xs font-medium hover:bg-slate-50"
                        >
                          Edit Fee
                        </button>
                      </div>
                    )}
                  </div>
                ))}
              </div>
            )}
          </div>
        )}
      </main>
    </div>
  )
}
