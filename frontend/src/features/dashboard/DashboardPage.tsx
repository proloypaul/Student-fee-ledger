import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { Activity, CheckCircle2, Database, Server } from 'lucide-react'
import { getSystemHealth } from '../../services/healthService'
import { LoadingSpinner } from '../../components/LoadingSpinner'
import { ErrorAlert } from '../../components/ErrorAlert'

const MODULES = [
  { name: 'Admin', description: 'Course, batch, and fee structure management' },
  { name: 'Admission', description: 'Student enrollment and initial ledger creation' },
  { name: 'Students', description: 'Student profiles, balances, and fee schedules' },
  { name: 'Payments', description: 'ACID-compliant fee collection and receipts' },
  { name: 'Reports', description: 'Financial summaries, dues, and audit logs' },
]

export function DashboardPage() {
  const { data, isLoading, isError, error, refetch } = useQuery({
    queryKey: ['system-health'],
    queryFn: getSystemHealth,
    retry: 1,
  })

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-6xl items-center justify-between px-6 py-4">
          <div className="flex items-center gap-3">
            <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-slate-900 text-white">
              <Server className="h-5 w-5" />
            </div>
            <div>
              <h1 className="text-lg font-semibold tracking-tight">Student Fee Ledger</h1>
              <p className="text-xs text-slate-500">Phase 01 — Foundation & Environment</p>
            </div>
          </div>
          <div className="flex items-center gap-3">
            <Link
              to="/reports/collections"
              className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm font-medium text-slate-700 hover:bg-slate-50"
            >
              Daily Reports
            </Link>
            <Link
              to="/students"
              className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm font-medium text-slate-700 hover:bg-slate-50"
            >
              Students
            </Link>
            <Link
              to="/admission"
              className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm font-medium text-slate-700 hover:bg-slate-50"
            >
              Student Admission
            </Link>
            <Link
              to="/admin"
              className="rounded-lg bg-slate-900 px-3 py-1.5 text-sm font-medium text-white hover:bg-slate-800"
            >
              Admin Setup
            </Link>
            <button
              type="button"
              onClick={() => refetch()}
              className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm font-medium text-slate-700 hover:bg-slate-50"
            >
              Refresh Health
            </button>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-6xl space-y-8 px-6 py-8">
        <section className="rounded-xl border border-slate-200 bg-white p-6 shadow-xs">
          <div className="mb-4 flex items-center gap-2">
            <Activity className="h-5 w-5 text-slate-700" />
            <h2 className="text-base font-semibold">System Health</h2>
          </div>

          {isLoading && <LoadingSpinner label="Checking backend, PostgreSQL, and Redis..." />}

          {isError && (
            <ErrorAlert
              title="Backend Health Check Failed"
              message={error instanceof Error ? error.message : 'Unable to reach backend API'}
            />
          )}

          {data && (
            <div className="space-y-4">
              <div className="flex flex-wrap items-center gap-4 text-sm">
                <span className="inline-flex items-center gap-1.5 rounded-full bg-emerald-50 px-3 py-1 font-medium text-emerald-700">
                  <CheckCircle2 className="h-4 w-4" />
                  Status: {data.status}
                </span>
                <span className="text-slate-600">Environment: {data.environment}</span>
                <span className="text-slate-600">
                  Latency: {data.totalDurationMs.toFixed(1)} ms
                </span>
              </div>

              <div className="grid gap-4 sm:grid-cols-2">
                {Object.entries(data.checks).map(([name, check]) => (
                  <div
                    key={name}
                    className="flex items-center justify-between rounded-lg border border-slate-200 bg-slate-50 px-4 py-3"
                  >
                    <div className="flex items-center gap-2.5">
                      <Database className="h-4 w-4 text-slate-600" />
                      <span className="font-medium capitalize">{name}</span>
                    </div>
                    <span className="text-sm font-medium text-emerald-700">
                      {check.status} ({check.durationMs.toFixed(1)} ms)
                    </span>
                  </div>
                ))}
              </div>
            </div>
          )}
        </section>

        <section>
          <h2 className="mb-4 text-base font-semibold text-slate-800">Planned Modules</h2>
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {MODULES.map((mod) => (
              <div
                key={mod.name}
                className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs"
              >
                <h3 className="font-semibold text-slate-900">{mod.name}</h3>
                <p className="mt-1 text-sm text-slate-600">{mod.description}</p>
              </div>
            ))}
          </div>
        </section>
      </main>
    </div>
  )
}
