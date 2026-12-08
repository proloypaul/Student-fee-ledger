import { useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { ArrowLeft } from 'lucide-react'
import { useStudentDetails } from './hooks/useStudents'
import { LoadingSpinner } from '../../components/LoadingSpinner'
import { ErrorAlert } from '../../components/ErrorAlert'
import { TakePaymentForm } from '../payments/components/TakePaymentForm'
import { useReversePayment } from '../payments/hooks/usePayments'

export function StudentDetailsPage() {
  const { studentId = '' } = useParams()
  const detailsQuery = useStudentDetails(studentId)
  const reverseMutation = useReversePayment(studentId)
  const [reversingPaymentId, setReversingPaymentId] = useState<string | null>(null)
  const [reversalReason, setReversalReason] = useState('')

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-6xl items-center gap-3 px-6 py-4">
          <Link to="/students" className="rounded-lg p-1.5 text-slate-600 hover:bg-slate-100">
            <ArrowLeft className="h-5 w-5" />
          </Link>
          <div>
            <h1 className="text-lg font-semibold">Student Financial Ledger</h1>
            <p className="text-xs text-slate-500">Course breakdown, payments &amp; reversals</p>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-6xl space-y-6 px-6 py-8">
        {detailsQuery.isLoading && <LoadingSpinner label="Loading student ledger..." />}
        {detailsQuery.isError && <ErrorAlert message={detailsQuery.error.message} />}

        {detailsQuery.data && (
          <>
            <section className="rounded-xl border border-slate-200 bg-white p-6 shadow-xs">
              <div className="flex flex-wrap items-start justify-between gap-4">
                <div>
                  <h2 className="text-xl font-bold">{detailsQuery.data.name}</h2>
                  <p className="text-sm text-slate-600">
                    {detailsQuery.data.studentCode} · {detailsQuery.data.mobile}
                  </p>
                </div>
                <div className="text-right text-sm text-slate-600">
                  <p className="font-medium text-slate-900">{detailsQuery.data.programName}</p>
                  <p>
                    Branch: {detailsQuery.data.branchName} ({detailsQuery.data.branchCode})
                  </p>
                </div>
              </div>
            </section>

            <section className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
              <div className="rounded-xl border border-slate-200 bg-white p-4">
                <p className="text-xs text-slate-500">Total Fee</p>
                <p className="mt-1 font-mono text-xl font-bold">
                  ৳{detailsQuery.data.financialSummary.totalFee.toLocaleString()}
                </p>
              </div>
              <div className="rounded-xl border border-slate-200 bg-white p-4">
                <p className="text-xs text-slate-500">
                  Discount ({detailsQuery.data.financialSummary.discountPercent}%)
                </p>
                <p className="mt-1 font-mono text-xl font-bold text-emerald-700">
                  -৳{detailsQuery.data.financialSummary.discount.toLocaleString()}
                </p>
              </div>
              <div className="rounded-xl border border-slate-200 bg-white p-4">
                <p className="text-xs text-slate-500">Total Paid (Valid)</p>
                <p className="mt-1 font-mono text-xl font-bold text-emerald-700">
                  ৳{detailsQuery.data.financialSummary.totalPaid.toLocaleString()}
                </p>
              </div>
              <div className="rounded-xl border border-slate-200 bg-white p-4">
                <p className="text-xs text-slate-500">Total Due</p>
                <p className="mt-1 font-mono text-xl font-bold text-amber-700">
                  ৳{detailsQuery.data.financialSummary.totalDue.toLocaleString()}
                </p>
              </div>
            </section>

            <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
              <h3 className="mb-3 font-semibold">Course-wise Fee Breakdown</h3>
              <table className="w-full text-left text-sm">
                <thead className="border-b border-slate-200 text-xs uppercase text-slate-500">
                  <tr>
                    <th className="py-2">Course</th>
                    <th className="py-2 text-right">Original Fee</th>
                    <th className="py-2 text-right">Discount</th>
                    <th className="py-2 text-right">Payable</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {detailsQuery.data.courses.map((c) => (
                    <tr key={c.courseId}>
                      <td className="py-2.5 font-medium">{c.courseName}</td>
                      <td className="py-2.5 text-right font-mono">৳{c.originalFee.toLocaleString()}</td>
                      <td className="py-2.5 text-right font-mono text-emerald-700">
                        -৳{c.discountAmount.toLocaleString()}
                      </td>
                      <td className="py-2.5 text-right font-mono font-semibold">
                        ৳{c.payableAmount.toLocaleString()}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </section>

            <div className="grid gap-6 lg:grid-cols-2">
              <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
                <h3 className="font-semibold">Payment History</h3>
                {reverseMutation.isError && <ErrorAlert message={reverseMutation.error.message} />}
                {detailsQuery.data.payments.length === 0 ? (
                  <p className="text-sm text-slate-500">No payments recorded yet.</p>
                ) : (
                  <div className="divide-y divide-slate-100 text-sm">
                    {detailsQuery.data.payments.map((p) => (
                      <div key={p.paymentId} className="py-3 space-y-2">
                        <div className="flex items-center justify-between">
                          <div>
                            <p className="font-mono font-medium">{p.receiptNumber}</p>
                            <p className="text-xs text-slate-500">{p.paymentMethod}</p>
                          </div>
                          <div className="flex items-center gap-3">
                            <div className="text-right">
                              <p className="font-mono font-semibold">৳{p.amount.toLocaleString()}</p>
                              {p.isReversed ? (
                                <span className="text-xs font-medium text-red-600">Reversed</span>
                              ) : (
                                <span className="text-xs font-medium text-emerald-700">Valid</span>
                              )}
                            </div>
                            {!p.isReversed && (
                              <button
                                type="button"
                                onClick={() => {
                                  setReversingPaymentId(p.paymentId)
                                  setReversalReason('')
                                }}
                                className="rounded border border-red-200 px-2.5 py-1 text-xs font-medium text-red-700 hover:bg-red-50"
                              >
                                Reverse
                              </button>
                            )}
                          </div>
                        </div>
                        {reversingPaymentId === p.paymentId && (
                          <div className="rounded-lg border border-red-200 bg-red-50 p-3 space-y-2">
                            <input
                              type="text"
                              value={reversalReason}
                              onChange={(e) => setReversalReason(e.target.value)}
                              placeholder="Mandatory reversal reason..."
                              className="w-full rounded border border-red-300 bg-white px-2.5 py-1.5 text-xs"
                            />
                            <div className="flex gap-2">
                              <button
                                type="button"
                                disabled={reverseMutation.isPending || reversalReason.trim().length < 3}
                                onClick={() =>
                                  reverseMutation.mutate(
                                    { paymentId: p.paymentId, payload: { reason: reversalReason.trim() } },
                                    { onSuccess: () => setReversingPaymentId(null) },
                                  )
                                }
                                className="rounded bg-red-700 px-3 py-1 text-xs font-medium text-white disabled:opacity-50"
                              >
                                {reverseMutation.isPending ? 'Reversing...' : 'Confirm Reversal'}
                              </button>
                              <button
                                type="button"
                                onClick={() => setReversingPaymentId(null)}
                                className="rounded border border-slate-300 bg-white px-3 py-1 text-xs font-medium"
                              >
                                Cancel
                              </button>
                            </div>
                          </div>
                        )}
                      </div>
                    ))}
                  </div>
                )}

                {detailsQuery.data.reversals.length > 0 && (
                  <div className="border-t border-slate-200 pt-4">
                    <h4 className="mb-2 text-xs font-semibold uppercase text-slate-500">
                      Reversal Audit History
                    </h4>
                    <div className="space-y-2 text-xs">
                      {detailsQuery.data.reversals.map((r) => (
                        <div key={r.reversalId} className="rounded bg-slate-50 p-2.5">
                          <div className="flex justify-between font-medium">
                            <span className="font-mono">{r.receiptNumber}</span>
                            <span className="text-red-700">-৳{r.amount.toLocaleString()}</span>
                          </div>
                          <p className="mt-1 text-slate-600">Reason: {r.reason}</p>
                        </div>
                      ))}
                    </div>
                  </div>
                )}
              </section>

              <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
                <h3 className="mb-3 font-semibold">Take Payment</h3>
                <TakePaymentForm
                  studentId={detailsQuery.data.studentId}
                  currentDue={detailsQuery.data.financialSummary.totalDue}
                />
              </section>
            </div>
          </>
        )}
      </main>
    </div>
  )
}
