import { useEffect, useMemo } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { Link } from 'react-router-dom'
import { ArrowLeft, CheckCircle2, UserPlus } from 'lucide-react'
import { useBranchContext } from '../../app/BranchContext'
import { usePrograms } from '../admin/hooks/useAdminQueries'
import { useAdmitStudent } from './hooks/useAdmission'
import { LoadingSpinner } from '../../components/LoadingSpinner'
import { ErrorAlert } from '../../components/ErrorAlert'

const admissionSchema = z.object({
  name: z.string().min(1, 'Student name is required'),
  mobile: z.string().min(6, 'Mobile number is required'),
  email: z.string().email('Invalid email').optional().or(z.literal('')),
  branchId: z.string().min(1, 'Branch is required'),
  programId: z.string().min(1, 'Program is required'),
  courseIds: z.array(z.string()).min(1, 'Select at least one course'),
  discountPercent: z
    .number()
    .min(0, 'Discount cannot be below 0%')
    .max(100, 'Discount cannot exceed 100%'),
})

type AdmissionFormValues = z.infer<typeof admissionSchema>

export function AdmissionPage() {
  const { branches, selectedBranchId, setSelectedBranchId, isLoading: branchesLoading } = useBranchContext()
  const programsQuery = usePrograms()
  const admitMutation = useAdmitStudent()

  const form = useForm<AdmissionFormValues>({
    resolver: zodResolver(admissionSchema),
    defaultValues: {
      name: '',
      mobile: '',
      email: '',
      branchId: selectedBranchId,
      programId: '',
      courseIds: [],
      discountPercent: 0,
    },
  })

  useEffect(() => {
    if (selectedBranchId) {
      form.setValue('branchId', selectedBranchId)
    }
  }, [selectedBranchId, form])

  const selectedProgramId = form.watch('programId')
  const selectedCourseIds = form.watch('courseIds')
  const discountPercent = form.watch('discountPercent') || 0

  const selectedProgram = useMemo(
    () => programsQuery.data?.find((p) => p.programId === selectedProgramId),
    [programsQuery.data, selectedProgramId],
  )

  const selectedCourses = useMemo(
    () => selectedProgram?.courses.filter((c) => selectedCourseIds.includes(c.courseId)) ?? [],
    [selectedProgram, selectedCourseIds],
  )

  const preview = useMemo(() => {
    const totalFee = selectedCourses.reduce((sum, c) => sum + c.fee, 0)
    const clampedDiscount = Math.min(100, Math.max(0, discountPercent))
    const discountAmount = Math.round((totalFee * clampedDiscount) / 100)
    const totalPayable = totalFee - discountAmount
    return { totalFee, discountAmount, totalPayable }
  }, [selectedCourses, discountPercent])

  const toggleCourse = (courseId: string) => {
    const current = form.getValues('courseIds')
    const next = current.includes(courseId)
      ? current.filter((id) => id !== courseId)
      : [...current, courseId]
    form.setValue('courseIds', next, { shouldValidate: true })
  }

  const onSubmit = (data: AdmissionFormValues) => {
    admitMutation.mutate({
      ...data,
      email: data.email || undefined,
      idempotencyKey: crypto.randomUUID(),
    })
  }

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-6xl items-center gap-3 px-6 py-4">
          <Link to="/" className="rounded-lg p-1.5 text-slate-600 hover:bg-slate-100">
            <ArrowLeft className="h-5 w-5" />
          </Link>
          <div>
            <h1 className="text-lg font-semibold">Student Admission</h1>
            <p className="text-xs text-slate-500">Enroll students with course-wise fee calculation</p>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-6xl px-6 py-8">
        {(branchesLoading || programsQuery.isLoading) && (
          <LoadingSpinner label="Loading branches and programs..." />
        )}

        <div className="grid gap-6 lg:grid-cols-3">
          <form
            onSubmit={form.handleSubmit(onSubmit)}
            className="lg:col-span-2 space-y-5 rounded-xl border border-slate-200 bg-white p-6 shadow-xs"
          >
            <div className="flex items-center gap-2">
              <UserPlus className="h-5 w-5 text-slate-700" />
              <h2 className="font-semibold">Admission Form</h2>
            </div>

            {admitMutation.isError && <ErrorAlert message={admitMutation.error.message} />}

            <div className="grid gap-4 sm:grid-cols-2">
              <div>
                <label className="block text-sm font-medium text-slate-700">Student Name</label>
                <input
                  {...form.register('name')}
                  placeholder="Rahim Ahmed"
                  className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
                />
                {form.formState.errors.name && (
                  <p className="mt-1 text-xs text-red-600">{form.formState.errors.name.message}</p>
                )}
              </div>
              <div>
                <label className="block text-sm font-medium text-slate-700">Mobile Number</label>
                <input
                  {...form.register('mobile')}
                  placeholder="017XXXXXXXX"
                  className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
                />
                {form.formState.errors.mobile && (
                  <p className="mt-1 text-xs text-red-600">{form.formState.errors.mobile.message}</p>
                )}
              </div>
            </div>

            <div className="grid gap-4 sm:grid-cols-2">
              <div>
                <label className="block text-sm font-medium text-slate-700">Branch</label>
                <select
                  {...form.register('branchId', {
                    onChange: (e) => setSelectedBranchId(e.target.value),
                  })}
                  className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
                >
                  <option value="">Select branch</option>
                  {branches.map((b) => (
                    <option key={b.branchId} value={b.branchId}>
                      {b.name} ({b.code})
                    </option>
                  ))}
                </select>
                {form.formState.errors.branchId && (
                  <p className="mt-1 text-xs text-red-600">{form.formState.errors.branchId.message}</p>
                )}
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700">Program</label>
                <select
                  {...form.register('programId', {
                    onChange: () => form.setValue('courseIds', []),
                  })}
                  className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
                >
                  <option value="">Select program</option>
                  {programsQuery.data?.map((p) => (
                    <option key={p.programId} value={p.programId}>
                      {p.name}
                    </option>
                  ))}
                </select>
                {form.formState.errors.programId && (
                  <p className="mt-1 text-xs text-red-600">{form.formState.errors.programId.message}</p>
                )}
              </div>
            </div>

            {selectedProgram && (
              <div>
                <label className="block text-sm font-medium text-slate-700">Select Courses</label>
                <div className="mt-2 grid gap-2 sm:grid-cols-2">
                  {selectedProgram.courses.map((course) => {
                    const checked = selectedCourseIds.includes(course.courseId)
                    return (
                      <label
                        key={course.courseId}
                        className={`flex cursor-pointer items-center justify-between rounded-lg border p-3 text-sm ${
                          checked ? 'border-slate-900 bg-slate-50' : 'border-slate-200'
                        }`}
                      >
                        <div className="flex items-center gap-2">
                          <input
                            type="checkbox"
                            checked={checked}
                            onChange={() => toggleCourse(course.courseId)}
                          />
                          <span className="font-medium">{course.name}</span>
                        </div>
                        <span className="font-mono text-xs">৳{course.fee.toLocaleString()}</span>
                      </label>
                    )
                  })}
                </div>
                {form.formState.errors.courseIds && (
                  <p className="mt-1 text-xs text-red-600">{form.formState.errors.courseIds.message}</p>
                )}
              </div>
            )}

            <div className="max-w-xs">
              <label className="block text-sm font-medium text-slate-700">Discount (%)</label>
              <input
                type="number"
                step="0.01"
                {...form.register('discountPercent', { valueAsNumber: true })}
                className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
              />
              {form.formState.errors.discountPercent && (
                <p className="mt-1 text-xs text-red-600">
                  {form.formState.errors.discountPercent.message}
                </p>
              )}
            </div>

            <button
              type="submit"
              disabled={admitMutation.isPending}
              className="rounded-lg bg-slate-900 px-5 py-2.5 text-sm font-medium text-white hover:bg-slate-800 disabled:opacity-50"
            >
              {admitMutation.isPending ? 'Admitting...' : 'Confirm Admission'}
            </button>
          </form>

          <div className="space-y-4">
            <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
              <h2 className="mb-3 font-semibold">Admission Calculation Preview</h2>
              <div className="space-y-2 text-sm">
                {selectedCourses.length === 0 && (
                  <p className="text-slate-500">Select courses to preview fees.</p>
                )}
                {selectedCourses.map((c) => (
                  <div key={c.courseId} className="flex justify-between">
                    <span>{c.name}</span>
                    <span className="font-mono">৳{c.fee.toLocaleString()}</span>
                  </div>
                ))}
                <hr className="my-2 border-slate-200" />
                <div className="flex justify-between font-medium">
                  <span>Total fee</span>
                  <span className="font-mono">৳{preview.totalFee.toLocaleString()}</span>
                </div>
                <div className="flex justify-between text-emerald-700">
                  <span>Discount ({discountPercent}%)</span>
                  <span className="font-mono">-৳{preview.discountAmount.toLocaleString()}</span>
                </div>
                <div className="flex justify-between border-t border-slate-200 pt-2 text-base font-bold">
                  <span>Total payable</span>
                  <span className="font-mono">৳{preview.totalPayable.toLocaleString()}</span>
                </div>
              </div>
            </div>

            {admitMutation.data && (
              <div className="rounded-xl border border-emerald-200 bg-emerald-50 p-5 text-emerald-900">
                <div className="flex items-center gap-2 font-semibold">
                  <CheckCircle2 className="h-5 w-5 text-emerald-600" />
                  <span>Student Admitted</span>
                </div>
                <p className="mt-1 text-xs">Code: {admitMutation.data.studentCode}</p>
                <p className="mt-2 text-sm font-medium">
                  Authoritative Payable: ৳{admitMutation.data.totalPayable.toLocaleString()}
                </p>
              </div>
            )}
          </div>
        </div>
      </main>
    </div>
  )
}
