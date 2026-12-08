import { useState } from 'react'
import { Link } from 'react-router-dom'
import { ArrowLeft } from 'lucide-react'
import { useBranches } from '../admin/hooks/useAdminQueries'
import { useDailyCollection } from './hooks/useReports'
import { LoadingSpinner } from '../../components/LoadingSpinner'
import { ErrorAlert } from '../../components/ErrorAlert'

function formatDhakaTime(iso: string) {
  return new Intl.DateTimeFormat('en-GB', {
    timeZone: 'Asia/Dhaka',
    dateStyle: 'medium',
    timeStyle: 'short',
  }).format(new Date(iso))
}

function getTodayDhakaDate(): string {
  return new Intl.DateTimeFormat('en-CA', {
    timeZone: 'Asia/Dhaka',
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
  }).format(new Date())
}

export function DailyCollectionPage() {
  const [branchId, setBranchId] = useState('')
  const [date, setDate] = useState(getTodayDhakaDate)

  const branchesQuery = useBranches()
  const reportQuery = useDailyCollection(branchId, date)

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-6xl items-center gap-3 px-6 py-4">
          <Link to="/" className="rounded-lg p-1.5 text-slate-600 hover:bg-slate-100">
            <ArrowLeft className="h-5 w-5" />
          </Link>
          <div>
            <h1 className="text-lg font-semibold">Daily Collection Report</h1>
            <p className="text-xs text-slate-500">All dates &amp; times in Asia/Dhaka (UTC+06:00)</p>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-6xl space-y-6 px-6 py-8">
        <div className="grid gap-4 rounded-xl border border-slate-200 bg-white p-5 sm:grid-cols-2">
          <div>
            <label className="block text-sm font-medium text-slate-700">Branch</label>
            <select
              value={branchId}
              onChange={(e) => setBranchId(e.target.value)}
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
            >
              <option value="">Select branch</option>
              {branchesQuery.data?.map((b) => (
                <option key={b.branchId} value={b.branchId}>
                  {b.name} ({b.code})
                </option>
              ))}
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium text-slate-700">Bangladesh Date</label>
            <input
              type="date"
              value={date}
              onChange={(e) => setDate(e.target.value)}
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
        </div>

        {reportQuery.isLoading && <LoadingSpinner label="Loading collection report..." />}
        {reportQuery.isError && <ErrorAlert message={reportQuery.error.message} />}

        {reportQuery.data && (
          <>
            <section className="grid gap-4 sm:grid-cols-3">
              <div className="rounded-xl border border-slate-200 bg-white p-5">
                <p className="text-xs text-slate-500">Total Payments</p>
                <p className="mt-1 font-mono text-2xl font-bold text-emerald-700">
                  ৳{reportQuery.data.totalPayments.toLocaleString()}
                </p>
              </div>
              <div className="rounded-xl border border-slate-200 bg-white p-5">
                <p className="text-xs text-slate-500">Total Reversals</p>
                <p className="mt-1 font-mono text-2xl font-bold text-red-700">
                  ৳{reportQuery.data.totalReversals.toLocaleString()}
                </p>
              </div>
              <div className="rounded-xl border border-slate-200 bg-white p-5">
                <p className="text-xs text-slate-500">Net Collection</p>
                <p className="mt-1 font-mono text-2xl font-bold">
                  ৳{reportQuery.data.netCollection.toLocaleString()}
                </p>
              </div>
            </section>

            <div className="grid gap-6 lg:grid-cols-2">
              <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
                <h2 className="mb-3 font-semibold">Payments ({reportQuery.data.payments.length})</h2>
                {reportQuery.data.payments.length === 0 ? (
                  <p className="text-sm text-slate-500">No payments on this date.</p>
                ) : (
                  <div className="divide-y divide-slate-100 text-sm">
                    {reportQuery.data.payments.map((p) => (
                      <div key={p.paymentId} className="flex items-center justify-between py-2.5">
                        <div>
                          <p className="font-mono font-medium">{p.receiptNumber}</p>
                          <p className="text-xs text-slate-500">
                            {p.studentName} · {formatDhakaTime(p.receivedAt)}
                          </p>
                        </div>
                        <span className="font-mono font-semibold text-emerald-700">
                          +৳{p.amount.toLocaleString()}
                        </span>
                      </div>
                    ))}
                  </div>
                )}
              </section>

              <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
                <h2 className="mb-3 font-semibold">Reversals ({reportQuery.data.reversals.length})</h2>
                {reportQuery.data.reversals.length === 0 ? (
                  <p className="text-sm text-slate-500">No reversals on this date.</p>
                ) : (
                  <div className="divide-y divide-slate-100 text-sm">
                    {reportQuery.data.reversals.map((r) => (
                      <div key={r.reversalId} className="flex items-center justify-between py-2.5">
                        <div>
                          <p className="font-mono font-medium">{r.receiptNumber}</p>
                          <p className="text-xs text-slate-500">
                            {r.studentName} · {formatDhakaTime(r.reversedAt)}
                          </p>
                          <p className="text-xs text-slate-600">Reason: {r.reason}</p>
                        </div>
                        <span className="font-mono font-semibold text-red-700">
                          -৳{r.amount.toLocaleString()}
                        </span>
                      </div>
                    ))}
                  </div>
                )}
              </section>
            </div>
          </>
        )}
      </main>
    </div>
  )
}
