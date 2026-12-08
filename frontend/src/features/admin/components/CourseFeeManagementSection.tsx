import { useState } from 'react'
import { useCourses, useUpdateCourseFee } from '../hooks/useAdminQueries'
import { LoadingSpinner } from '../../../components/LoadingSpinner'
import { ErrorAlert } from '../../../components/ErrorAlert'

export function CourseFeeManagementSection() {
  const [editingCourseId, setEditingCourseId] = useState<string | null>(null)
  const [editingFee, setEditingFee] = useState<string>('')

  const coursesQuery = useCourses()
  const updateFeeMutation = useUpdateCourseFee()

  const handleSave = (courseId: string) => {
    updateFeeMutation.mutate(
      { courseId, fee: Number(editingFee) },
      { onSuccess: () => setEditingCourseId(null) },
    )
  }

  return (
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
                    onClick={() => handleSave(c.courseId)}
                    disabled={updateFeeMutation.isPending}
                    className="rounded-lg bg-slate-900 px-3 py-1 text-xs font-medium text-white disabled:opacity-50"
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
  )
}
