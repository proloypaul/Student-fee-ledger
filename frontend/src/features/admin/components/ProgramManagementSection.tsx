import { useFieldArray, useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { Plus, Trash2 } from 'lucide-react'
import { useCreateProgram, usePrograms } from '../hooks/useAdminQueries'
import { LoadingSpinner } from '../../../components/LoadingSpinner'
import { ErrorAlert } from '../../../components/ErrorAlert'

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

export function ProgramManagementSection() {
  const programsQuery = usePrograms()
  const createProgramMutation = useCreateProgram()

  const form = useForm<ProgramFormValues>({
    resolver: zodResolver(programSchema),
    defaultValues: { name: '', description: '', courses: [{ name: '', fee: 0 }] },
  })

  const { fields, append, remove } = useFieldArray({
    control: form.control,
    name: 'courses',
  })

  const onSubmit = (data: ProgramFormValues) => {
    createProgramMutation.mutate(data, {
      onSuccess: () =>
        form.reset({ name: '', description: '', courses: [{ name: '', fee: 0 }] }),
    })
  }

  return (
    <div className="grid gap-6 lg:grid-cols-3">
      <form
        onSubmit={form.handleSubmit(onSubmit)}
        className="space-y-4 rounded-xl border border-slate-200 bg-white p-5 shadow-xs"
      >
        <h2 className="font-semibold">Create Program</h2>
        {createProgramMutation.isError && (
          <ErrorAlert message={createProgramMutation.error.message} />
        )}
        <div>
          <label className="block text-sm font-medium text-slate-700">Program Name</label>
          <input
            {...form.register('name')}
            placeholder="Web Development - Spring 2027"
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
          {form.formState.errors.name && (
            <p className="mt-1 text-xs text-red-600">{form.formState.errors.name.message}</p>
          )}
        </div>
        <div>
          <label className="block text-sm font-medium text-slate-700">Description</label>
          <input
            {...form.register('description')}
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
                {...form.register(`courses.${index}.name`)}
                placeholder="Course name"
                className="w-full rounded-lg border border-slate-300 px-2.5 py-1.5 text-sm"
              />
              <input
                type="number"
                {...form.register(`courses.${index}.fee`, { valueAsNumber: true })}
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
  )
}
