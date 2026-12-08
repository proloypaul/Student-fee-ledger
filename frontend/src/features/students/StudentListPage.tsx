import { useState } from 'react'
import { Link } from 'react-router-dom'
import { ArrowLeft, Search } from 'lucide-react'
import { useStudents } from './hooks/useStudents'
import { LoadingSpinner } from '../../components/LoadingSpinner'
import { ErrorAlert } from '../../components/ErrorAlert'

export function StudentListPage() {
  const [search, setSearch] = useState('')
  const [page, setPage] = useState(1)

  const studentsQuery = useStudents(search, page, 10)

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-6xl items-center justify-between px-6 py-4">
          <div className="flex items-center gap-3">
            <Link to="/" className="rounded-lg p-1.5 text-slate-600 hover:bg-slate-100">
              <ArrowLeft className="h-5 w-5" />
            </Link>
            <div>
              <h1 className="text-lg font-semibold">Students &amp; Fee Ledger</h1>
              <p className="text-xs text-slate-500">Search students and inspect balances</p>
            </div>
          </div>
          <Link
            to="/admission"
            className="rounded-lg bg-slate-900 px-3 py-1.5 text-sm font-medium text-white hover:bg-slate-800"
          >
            New Admission
          </Link>
        </div>
      </header>

      <main className="mx-auto max-w-6xl space-y-6 px-6 py-8">
        <div className="relative max-w-md">
          <Search className="absolute left-3 top-2.5 h-4 w-4 text-slate-400" />
          <input
            type="text"
            value={search}
            onChange={(e) => {
              setSearch(e.target.value)
              setPage(1)
            }}
            placeholder="Search by name, mobile, or student code..."
            className="w-full rounded-lg border border-slate-300 bg-white py-2 pl-9 pr-3 text-sm"
          />
        </div>

        <div className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-xs">
          {studentsQuery.isLoading && (
            <div className="p-6">
              <LoadingSpinner label="Loading students..." />
            </div>
          )}
          {studentsQuery.isError && (
            <div className="p-6">
              <ErrorAlert message={studentsQuery.error.message} />
            </div>
          )}
          {studentsQuery.data && (
            <>
              <div className="overflow-x-auto">
                <table className="w-full text-left text-sm">
                  <thead className="border-b border-slate-200 bg-slate-50 text-xs uppercase text-slate-500">
                    <tr>
                      <th className="px-4 py-3">Student</th>
                      <th className="px-4 py-3">Mobile</th>
                      <th className="px-4 py-3">Program</th>
                      <th className="px-4 py-3 text-right">Payable</th>
                      <th className="px-4 py-3 text-right">Paid</th>
                      <th className="px-4 py-3 text-right">Due</th>
                      <th className="px-4 py-3 text-right">Action</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100">
                    {studentsQuery.data.items.length === 0 && (
                      <tr>
                        <td colSpan={7} className="px-4 py-6 text-center text-slate-500">
                          No students found.
                        </td>
                      </tr>
                    )}
                    {studentsQuery.data.items.map((s) => (
                      <tr key={s.studentId} className="hover:bg-slate-50">
                        <td className="px-4 py-3">
                          <p className="font-medium">{s.name}</p>
                          <p className="text-xs text-slate-500">{s.studentCode}</p>
                        </td>
                        <td className="px-4 py-3">{s.mobile}</td>
                        <td className="px-4 py-3">{s.programName}</td>
                        <td className="px-4 py-3 text-right font-mono">
                          ৳{s.totalPayable.toLocaleString()}
                        </td>
                        <td className="px-4 py-3 text-right font-mono text-emerald-700">
                          ৳{s.totalPaid.toLocaleString()}
                        </td>
                        <td className="px-4 py-3 text-right font-mono">
                          <span
                            className={`rounded-full px-2 py-0.5 text-xs font-semibold ${
                              s.totalDue > 0
                                ? 'bg-amber-50 text-amber-700'
                                : 'bg-emerald-50 text-emerald-700'
                            }`}
                          >
                            ৳{s.totalDue.toLocaleString()}
                          </span>
                        </td>
                        <td className="px-4 py-3 text-right">
                          <Link
                            to={`/students/${s.studentId}`}
                            className="text-xs font-medium text-slate-900 underline hover:text-slate-700"
                          >
                            View Ledger
                          </Link>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>

              <div className="flex items-center justify-between border-t border-slate-200 px-4 py-3 text-xs text-slate-600">
                <span>
                  Page {studentsQuery.data.page} of {Math.max(1, studentsQuery.data.totalPages)} (
                  {studentsQuery.data.totalCount} students)
                </span>
                <div className="flex gap-2">
                  <button
                    type="button"
                    disabled={page <= 1}
                    onClick={() => setPage((p) => p - 1)}
                    className="rounded border border-slate-300 px-2.5 py-1 disabled:opacity-50"
                  >
                    Previous
                  </button>
                  <button
                    type="button"
                    disabled={page >= studentsQuery.data.totalPages}
                    onClick={() => setPage((p) => p + 1)}
                    className="rounded border border-slate-300 px-2.5 py-1 disabled:opacity-50"
                  >
                    Next
                  </button>
                </div>
              </div>
            </>
          )}
        </div>
      </main>
    </div>
  )
}
