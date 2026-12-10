import type { Page, Route } from '@playwright/test'

export const branchOneId = '11111111-1111-4111-8111-111111111111'
export const branchTwoId = '22222222-2222-4222-8222-222222222222'
export const studentId = 'aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa'
export const programId = 'bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb'
export const courseOneId = 'cccccccc-cccc-4ccc-8ccc-cccccccccccc'
export const courseTwoId = 'dddddddd-dddd-4ddd-8ddd-dddddddddddd'
export const paymentId = 'eeeeeeee-eeee-4eee-8eee-eeeeeeeeeeee'

export const branches = [
  { branchId: branchOneId, code: '01', name: 'Dhaka Main', address: 'Dhaka', isActive: true, createdAt: '2026-01-01T00:00:00Z' },
  { branchId: branchTwoId, code: '02', name: 'Chattogram', address: 'Chattogram', isActive: true, createdAt: '2026-01-01T00:00:00Z' },
]

export const programs = [{
  programId,
  name: 'Web Development Spring 2027',
  description: 'Full stack course',
  startDate: '2027-01-01T00:00:00Z',
  endDate: null,
  isActive: true,
  createdAt: '2026-01-01T00:00:00Z',
  courses: [
    { courseId: courseOneId, code: 'FE', name: 'Frontend', fee: 6000, isActive: true, createdAt: '2026-01-01T00:00:00Z' },
    { courseId: courseTwoId, code: 'BE', name: 'Backend', fee: 4000, isActive: true, createdAt: '2026-01-01T00:00:00Z' },
  ],
}]

export function envelope<T>(data: T) {
  return { success: true, data, error: null, timestamp: '2026-12-11T00:00:00Z' }
}

export async function installCommonRoutes(page: Page) {
  await page.route('**/api/**', async (route: Route) => {
    const { pathname } = new URL(route.request().url())

    if (pathname === '/api/branches' && route.request().method() === 'GET') {
      return route.fulfill({ json: envelope(branches) })
    }
    if (pathname === '/api/programs' && route.request().method() === 'GET') {
      return route.fulfill({ json: envelope(programs) })
    }
    if (pathname === '/api/courses' && route.request().method() === 'GET') {
      return route.fulfill({ json: envelope(programs.flatMap((program) => program.courses)) })
    }
    if (pathname === '/api/health') {
      return route.fulfill({ json: envelope({ status: 'Healthy', environment: 'Testing', totalDurationMs: 2, checks: {} }) })
    }

    return route.fulfill({
      status: 404,
      json: { success: false, data: null, error: { code: 'NOT_FOUND', message: `Unmocked test API route: ${pathname}` } },
    })
  })
}

export const initialStudent = {
  studentId,
  studentCode: 'STU-20261211-ABC123',
  name: 'Rahim Ahmed',
  mobile: '01712345678',
  email: 'rahim@example.com',
  branchName: 'Dhaka Main',
  branchCode: '01',
  programName: 'Web Development Spring 2027',
  enrolledAt: '2026-12-11T08:00:00Z',
  financialSummary: { totalFee: 10000, discountPercent: 0, discount: 0, totalPayable: 10000, totalPaid: 0, totalDue: 10000 },
  courses: [{ courseId: courseOneId, courseName: 'Frontend', originalFee: 10000, discountAmount: 0, payableAmount: 10000 }],
  payments: [] as Array<Record<string, unknown>>,
  reversals: [] as Array<Record<string, unknown>>,
}
