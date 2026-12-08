import { useState } from 'react'
import { Link } from 'react-router-dom'
import { ArrowLeft, BookOpen, Building2, GraduationCap } from 'lucide-react'
import { BranchManagementSection } from './components/BranchManagementSection'
import { ProgramManagementSection } from './components/ProgramManagementSection'
import { CourseFeeManagementSection } from './components/CourseFeeManagementSection'

type AdminTab = 'branches' | 'programs' | 'courses'

export function AdminSetupPage() {
  const [activeTab, setActiveTab] = useState<AdminTab>('branches')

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

        {activeTab === 'branches' && <BranchManagementSection />}
        {activeTab === 'programs' && <ProgramManagementSection />}
        {activeTab === 'courses' && <CourseFeeManagementSection />}
      </main>
    </div>
  )
}
