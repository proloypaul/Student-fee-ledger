import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import { BranchProvider } from './BranchContext'
import { AppLayout } from '../components/AppLayout'
import { DashboardPage } from '../features/dashboard/DashboardPage'
import { AdminSetupPage } from '../features/admin/AdminSetupPage'
import { AdmissionPage } from '../features/admission/AdmissionPage'
import { StudentListPage } from '../features/students/StudentListPage'
import { StudentDetailsPage } from '../features/students/StudentDetailsPage'
import { DailyCollectionPage } from '../features/reports/DailyCollectionPage'
import { BranchDueReportPage } from '../features/reports/BranchDueReportPage'

export function AppRouter() {
  return (
    <BrowserRouter>
      <BranchProvider>
        <Routes>
          <Route element={<AppLayout />}>
            <Route path="/" element={<DashboardPage />} />
            <Route path="/admin" element={<AdminSetupPage />} />
            <Route path="/admission" element={<AdmissionPage />} />
            <Route path="/students" element={<StudentListPage />} />
            <Route path="/students/:studentId" element={<StudentDetailsPage />} />
            <Route path="/reports/collections" element={<DailyCollectionPage />} />
            <Route path="/reports/due" element={<BranchDueReportPage />} />
            <Route path="*" element={<Navigate to="/" replace />} />
          </Route>
        </Routes>
      </BranchProvider>
    </BrowserRouter>
  )
}
