import { Link } from 'react-router-dom'
import { ArrowLeft } from 'lucide-react'
import { useBranchContext } from '../../app/BranchContext'
import { useBranchDueReport } from './hooks/useReports'
import { LoadingSpinner } from '../../components/LoadingSpinner'
import { ErrorAlert } from '../../components/ErrorAlert'

export function BranchDueReportPage() {
  const { selectedBranchId } = useBranchContext()
  const reportQuery = useBranchDueReport(selectedBranchId)

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-6xl items-center gap-3 px-6 py-4">
          <Link to="/" className="rounded-lg p-1.5 text-slate-600 hover:bg-slate-100">
            <ArrowLeft className="h-5 w-5" />
          </Link>
          <div>
            <h1 className="text-lg font-semibold">Branch Due Report</h1>
            <p className="text-xs text-slate-500">Outstanding due grouped by program</p>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-6xl space-y-6 px-6 py-8">
        {reportQuery.isLoading && <LoadingSpinner label="Loading branch due report..." />}
        {reportQuery.isError && <ErrorAlert message={reportQuery.error.message} />}

        {reportQuery.data && (
          <>
            <section className="grid gap-4 sm:grid-cols-2">
              <div className="rounded-xl border border-slate-200 bg-white p-5">
                <p className="text-xs text-slate-500">Admitted Students</p>
                <p className="mt-1 font-mono text-2xl font-bold">
                  {reportQuery.data.totalStudents.toLocaleString()}
                </p>
              </div>
              <div className="rounded-xl border border-slate-200 bg-white p-5">
                <p className="text-xs text-slate-500">Total Outstanding Due</p>
                <p className="mt-1 font-mono text-2xl font-bold text-amber-700">
                  ৳{reportQuery.data.totalDue.toLocaleString()}
                </p>
              </div>
            </section>

            <section className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-xs">
              <div className="border-b border-slate-200 px-5 py-4">
                <h2 className="font-semibold">{reportQuery.data.branchName} · Program Summary</h2>
              </div>
              <div className="overflow-x-auto">
                <table className="w-full text-left text-sm">
                  <thead className="bg-slate-50 text-xs uppercase text-slate-500">
                    <tr>
                      <th className="px-5 py-3">Program</th>
                      <th className="px-5 py-3 text-right">Students</th>
                      <th className="px-5 py-3 text-right">Total Due</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100">
                    {reportQuery.data.programs.map((program) => (
                      <tr key={program.programId}>
                        <td className="px-5 py-3 font-medium">{program.programName}</td>
                        <td className="px-5 py-3 text-right">{program.studentCount.toLocaleString()}</td>
                        <td className="px-5 py-3 text-right font-mono font-semibold text-amber-700">
                          ৳{program.totalDue.toLocaleString()}
                        </td>
                      </tr>
                    ))}
                    {reportQuery.data.programs.length === 0 && (
                      <tr>
                        <td colSpan={3} className="px-5 py-8 text-center text-slate-500">
                          No admitted students found for this branch.
                        </td>
                      </tr>
                    )}
                  </tbody>
                </table>
              </div>
            </section>
          </>
        )}
      </main>
    </div>
  )
}
