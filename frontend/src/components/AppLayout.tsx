import { useState } from 'react'
import { NavLink, Outlet } from 'react-router-dom'
import {
  BarChart3,
  Building2,
  LayoutDashboard,
  Menu,
  Settings,
  UserPlus,
  Users,
  X,
} from 'lucide-react'
import { useBranchContext } from '../app/BranchContext'

const NAV_ITEMS = [
  { to: '/', label: 'Overview', icon: LayoutDashboard, end: true },
  { to: '/admin', label: 'Setup Management', icon: Settings },
  { to: '/admission', label: 'Student Admission', icon: UserPlus },
  { to: '/students', label: 'Student List', icon: Users },
  { to: '/reports/collections', label: 'Daily Collection', icon: BarChart3 },
  { to: '/reports/due', label: 'Branch Due Report', icon: BarChart3 },
]

export function AppLayout() {
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false)
  const { branches, selectedBranchId, setSelectedBranchId, isLoading } = useBranchContext()

  const navLinks = (onNavigate?: () => void) => (
    <nav className="flex-1 space-y-1 p-3">
      {NAV_ITEMS.map(({ to, label, icon: Icon, end }) => (
        <NavLink
          key={to}
          to={to}
          end={end}
          onClick={onNavigate}
          className={({ isActive }) =>
            `flex items-center gap-2.5 rounded-lg px-3 py-2 text-sm font-medium transition-colors ${
              isActive
                ? 'bg-slate-900 text-white'
                : 'text-slate-600 hover:bg-slate-100 hover:text-slate-900'
            }`
          }
        >
          <Icon className="h-4 w-4 shrink-0" />
          <span>{label}</span>
        </NavLink>
      ))}
    </nav>
  )

  return (
    <div className="flex h-screen overflow-hidden bg-slate-50 text-slate-900">
      {/* Desktop sticky sidebar */}
      <aside className="hidden w-64 shrink-0 flex-col border-r border-slate-200 bg-white md:flex">
        <div className="border-b border-slate-200 px-5 py-4">
          <h1 className="text-base font-bold tracking-tight">Student Fee Ledger</h1>
          <p className="text-xs text-slate-500">Operational Console</p>
        </div>
        {navLinks()}
      </aside>

      {/* Mobile slide-over drawer */}
      {mobileMenuOpen && (
        <div className="fixed inset-0 z-50 flex md:hidden">
          <div
            className="fixed inset-0 bg-slate-900/50"
            onClick={() => setMobileMenuOpen(false)}
          />
          <aside className="relative z-10 flex w-64 flex-col bg-white shadow-xl">
            <div className="flex items-center justify-between border-b border-slate-200 px-5 py-4">
              <div>
                <h1 className="text-base font-bold tracking-tight">Student Fee Ledger</h1>
                <p className="text-xs text-slate-500">Operational Console</p>
              </div>
              <button
                type="button"
                onClick={() => setMobileMenuOpen(false)}
                className="rounded-lg p-1 text-slate-500 hover:bg-slate-100"
                aria-label="Close menu"
              >
                <X className="h-5 w-5" />
              </button>
            </div>
            {navLinks(() => setMobileMenuOpen(false))}
          </aside>
        </div>
      )}

      {/* Main content with independently scrollable body */}
      <div className="flex min-w-0 flex-1 flex-col overflow-hidden">
        <header className="flex shrink-0 flex-wrap items-center justify-between gap-4 border-b border-slate-200 bg-white px-4 py-3 sm:px-6">
          <div className="flex items-center gap-2 md:hidden">
            <button
              type="button"
              onClick={() => setMobileMenuOpen(true)}
              className="rounded-lg p-1.5 text-slate-600 hover:bg-slate-100"
              aria-label="Open menu"
            >
              <Menu className="h-5 w-5" />
            </button>
            <span className="text-sm font-bold">Student Fee Ledger</span>
          </div>

          <div className="ml-auto flex items-center gap-2.5">
            <Building2 className="h-4 w-4 shrink-0 text-slate-500" />
            <label htmlFor="global-branch-select" className="hidden text-xs font-medium text-slate-500 sm:inline">
              Current Branch:
            </label>
            <select
              id="global-branch-select"
              value={selectedBranchId}
              disabled={isLoading}
              onChange={(e) => setSelectedBranchId(e.target.value)}
              className="rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-sm font-medium"
            >
              {branches.length === 0 && <option value="">No branches</option>}
              {branches.map((b) => (
                <option key={b.branchId} value={b.branchId}>
                  {b.name} ({b.code})
                </option>
              ))}
            </select>
          </div>
        </header>

        <div className="flex-1 overflow-y-auto">
          <Outlet />
        </div>
      </div>
    </div>
  )
}
