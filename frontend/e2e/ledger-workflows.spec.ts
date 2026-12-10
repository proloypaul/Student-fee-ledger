import { expect, test } from '@playwright/test'
import {
  branches,
  branchOneId,
  branchTwoId,
  courseOneId,
  courseTwoId,
  envelope,
  initialStudent,
  installCommonRoutes,
  paymentId,
  programId,
  programs,
  studentId,
} from './api-fixtures'

test.beforeEach(async ({ page }) => {
  await installCommonRoutes(page)
})

test('admin can create a branch and a program with courses, and update a course fee', async ({ page }) => {
  const createdBranches = [...branches]
  const createdPrograms = [...programs]
  let updatedFee = 6000

  await page.route('**/api/**', async (route) => {
    const url = new URL(route.request().url())
    if (url.pathname === '/api/branches' && route.request().method() === 'GET') {
      return route.fulfill({ json: envelope(createdBranches) })
    }
    if (url.pathname === '/api/branches' && route.request().method() === 'POST') {
      const body = route.request().postDataJSON()
      const branch = { branchId: '33333333-3333-4333-8333-333333333333', ...body, isActive: true, createdAt: '2026-12-11T00:00:00Z' }
      createdBranches.push(branch)
      return route.fulfill({ status: 201, json: envelope(branch) })
    }
    if (url.pathname === '/api/programs' && route.request().method() === 'GET') {
      return route.fulfill({ json: envelope(createdPrograms) })
    }
    if (url.pathname === '/api/programs' && route.request().method() === 'POST') {
      const body = route.request().postDataJSON()
      const program = {
        programId: '44444444-4444-4444-8444-444444444444', ...body,
        startDate: '2027-01-01T00:00:00Z', endDate: null, isActive: true,
        createdAt: '2026-12-11T00:00:00Z',
        courses: body.courses.map((course: { name: string; fee: number }, index: number) => ({
          courseId: `55555555-5555-4555-8555-55555555555${index}`,
          code: `C${index}`, ...course, isActive: true, createdAt: '2026-12-11T00:00:00Z',
        })),
      }
      createdPrograms.push(program)
      return route.fulfill({ status: 201, json: envelope(program) })
    }
    if (url.pathname === '/api/courses' && route.request().method() === 'GET') {
      return route.fulfill({ json: envelope(createdPrograms.flatMap((p) => p.courses)) })
    }
    if (url.pathname.endsWith(`/courses/${courseOneId}`) && route.request().method() === 'PATCH') {
      updatedFee = route.request().postDataJSON().fee
      const course = { ...programs[0].courses[0], fee: updatedFee }
      return route.fulfill({ json: envelope(course) })
    }
    return route.fallback()
  })

  await page.goto('/admin')
  await page.getByPlaceholder('01').fill('03')
  await page.getByPlaceholder('Dhaka Main').fill('Sylhet')
  await page.getByRole('button', { name: 'Create Branch' }).click()
  await expect(page.getByText('Sylhet', { exact: true })).toBeVisible()

  await page.getByRole('button', { name: 'Programs' }).click()
  await page.getByPlaceholder('Web Development - Spring 2027').fill('QA Automation 2027')
  await page.getByPlaceholder('Course name').fill('Testing Fundamentals')
  await page.locator('input[placeholder="Fee"]').fill('8500')
  await page.getByRole('button', { name: 'Create Program' }).click()
  await expect(page.getByText('QA Automation 2027')).toBeVisible()

  await page.getByRole('button', { name: 'Course Fees' }).click()
  await page.getByRole('button', { name: 'Edit Fee' }).first().click()
  await page.locator('input[type="number"]').fill('7000')
  await page.getByRole('button', { name: 'Save' }).click()
  await expect.poll(() => updatedFee).toBe(7000)
})

test('branch selection persists and mobile navigation opens and navigates', async ({ page }) => {
  await page.goto('/')
  const branchSelector = page.getByLabel('Current Branch:')
  await branchSelector.selectOption(branchTwoId)
  await page.reload()
  await expect(page.getByLabel('Current Branch:')).toHaveValue(branchTwoId)

  await page.setViewportSize({ width: 390, height: 844 })
  await page.getByRole('button', { name: 'Open menu' }).click()
  await page.getByRole('navigation').getByRole('link', { name: 'Student Admission' }).click()
  await expect(page).toHaveURL(/\/admission$/)
  await expect(page.getByRole('heading', { name: 'Admission Form' })).toBeVisible()
})

test('cashier admits a student and sees the server calculated fee', async ({ page }) => {
  let submitted: Record<string, unknown> | undefined
  await page.route('**/api/students', async (route) => {
    if (route.request().method() === 'POST') {
      submitted = route.request().postDataJSON()
      return route.fulfill({ status: 201, json: envelope({
        studentId, studentCode: 'STU-20261211-NEW001', name: 'Nadia Rahman', mobile: '01812345678',
        enrollmentId: '99999999-9999-4999-8999-999999999999', branchId: branchOneId, programId,
        totalFee: 10000, discountPercent: 10, discountAmount: 1000, totalPayable: 9000,
        enrolledAt: '2026-12-11T08:00:00Z', courses: [],
      }) })
    }
    return route.fallback()
  })

  await page.goto('/admission')
  await page.getByPlaceholder('Rahim Ahmed').fill('Nadia Rahman')
  await page.getByPlaceholder('017XXXXXXXX').fill('01812345678')
  await page.locator('form select').nth(1).selectOption(programId)
  await page.getByRole('checkbox').nth(0).check()
  await page.getByRole('checkbox').nth(1).check()
  await page.locator('input[type="number"]').last().fill('10')
  await expect(page.getByText('৳9,000')).toBeVisible()
  await page.getByRole('button', { name: 'Confirm Admission' }).click()
  await expect(page.getByText('Student Admitted')).toBeVisible()
  await expect(page.getByText('Authoritative Payable: ৳9,000')).toBeVisible()
  expect(submitted).toMatchObject({
    name: 'Nadia Rahman', mobile: '01812345678', branchId: branchOneId, programId,
    courseIds: [courseOneId, courseTwoId], discountPercent: 10,
  })
})

test('student search, payment, reversal, and both reports work through browser interactions', async ({ page }) => {
  const details = structuredClone(initialStudent)
  let paymentPayload: Record<string, unknown> | undefined
  let reversalPayload: Record<string, unknown> | undefined

  await page.route('**/api/students**', async (route) => {
    if (route.request().method() === 'GET') {
      const search = new URL(route.request().url()).searchParams.get('search') ?? ''
      const items = !search || 'Rahim Ahmed'.toLowerCase().includes(search.toLowerCase())
        ? [{ studentId, studentCode: details.studentCode, name: details.name, mobile: details.mobile,
            programName: details.programName, totalPayable: 10000, totalPaid: details.financialSummary.totalPaid,
            totalDue: details.financialSummary.totalDue }]
        : []
      return route.fulfill({ json: envelope({ items, page: 1, pageSize: 10, totalCount: items.length, totalPages: 1 }) })
    }
    return route.fallback()
  })
  await page.route(`**/api/students/${studentId}`, (route) => route.fulfill({ json: envelope(details) }))
  await page.route(`**/api/students/${studentId}/payments`, async (route) => {
    if (route.request().method() === 'POST') {
      paymentPayload = route.request().postDataJSON()
      details.payments = [{ paymentId, receiptNumber: '0100000001', amount: 2500, paymentMethod: 'Cash', paidAt: '2026-12-11T09:00:00Z', isReversed: false }]
      details.financialSummary.totalPaid = 2500
      details.financialSummary.totalDue = 7500
      return route.fulfill({ status: 201, json: envelope({
        paymentId, studentId, enrollmentId: '99999999-9999-4999-8999-999999999999',
        branchId: branchOneId, branchName: 'Dhaka Main', receiptNumber: '0100000001', amount: 2500,
        paymentMethod: 'Cash', paidAt: '2026-12-11T09:00:00Z', remainingDue: 7500,
      }) })
    }
    return route.fallback()
  })
  await page.route(`**/api/payments/${paymentId}/reversal`, async (route) => {
    reversalPayload = route.request().postDataJSON()
    details.payments[0].isReversed = true
    details.financialSummary.totalPaid = 0
    details.financialSummary.totalDue = 10000
    details.reversals = [{ reversalId: 'ffffffff-ffff-4fff-8fff-ffffffffffff', paymentId, receiptNumber: '0100000001', amount: 2500, reason: 'Wrong amount', reversedAt: '2026-12-11T10:00:00Z' }]
    return route.fulfill({ status: 201, json: envelope({
      reversalId: 'ffffffff-ffff-4fff-8fff-ffffffffffff', paymentId, receiptNumber: '0100000001',
      amount: 2500, reason: 'Wrong amount', reversedAt: '2026-12-11T10:00:00Z', newDue: 10000,
    }) })
  })
  await page.route(`**/api/branches/${branchOneId}/collections**`, (route) => route.fulfill({ json: envelope({
    branchId: branchOneId, branchName: 'Dhaka Main', date: '2026-12-11', totalPayments: 2500,
    totalReversals: 2500, netCollection: 0, payments: [], reversals: [],
  }) }))
  await page.route(`**/api/branches/${branchOneId}/due-report`, (route) => route.fulfill({ json: envelope({
    branchId: branchOneId, branchName: 'Dhaka Main', totalStudents: 1, totalDue: 10000,
    programs: [{ programId, programName: 'Web Development Spring 2027', studentCount: 1, totalDue: 10000 }],
  }) }))

  await page.goto('/students')
  await page.getByPlaceholder('Search by name, mobile, or student code...').fill('Rahim')
  await expect(page.getByText('Rahim Ahmed')).toBeVisible()
  await page.getByRole('link', { name: 'View Ledger' }).click()
  await expect(page.getByRole('heading', { name: 'Rahim Ahmed' })).toBeVisible()

  await page.locator('form input[type="number"]').first().fill('2500')
  await page.getByRole('button', { name: 'Submit Payment' }).click()
  await expect(page.getByText('Payment Recorded')).toBeVisible()
  await expect(page.getByText('Receipt: 0100000001')).toBeVisible()
  expect(paymentPayload).toMatchObject({ branchId: branchOneId, amount: 2500, paymentMethod: 'Cash' })

  await page.getByRole('button', { name: 'Reverse' }).click()
  await page.getByPlaceholder('Mandatory reversal reason...').fill('Wrong amount')
  await page.getByRole('button', { name: 'Confirm Reversal' }).click()
  await expect(page.getByText('Reversal Audit History')).toBeVisible()
  await expect(page.getByText('Reason: Wrong amount')).toBeVisible()
  expect(reversalPayload).toEqual({ reason: 'Wrong amount' })

  await page.getByRole('link', { name: 'Daily Collection' }).click()
  await expect(page.getByRole('heading', { name: 'Daily Collection Report' })).toBeVisible()
  await expect(page.getByText('Net Collection')).toBeVisible()
  await page.getByRole('link', { name: 'Branch Due Report' }).click()
  await expect(page.getByRole('heading', { name: 'Branch Due Report' })).toBeVisible()
  await expect(page.getByText('Web Development Spring 2027')).toBeVisible()
})

test('loading and API failure states are visible to users', async ({ page }) => {
  let releaseReport: (() => void) | undefined
  await page.route(`**/api/branches/${branchOneId}/collections**`, async (route) => {
    await new Promise<void>((resolve) => { releaseReport = resolve })
    await route.fulfill({ json: envelope({
      branchId: branchOneId, branchName: 'Dhaka Main', date: '2026-12-11', totalPayments: 0,
      totalReversals: 0, netCollection: 0, payments: [], reversals: [],
    }) })
  })
  await page.goto('/reports/collections')
  await expect(page.getByText('Loading collection report...')).toBeVisible()
  await expect.poll(() => Boolean(releaseReport)).toBe(true)
  releaseReport?.()
  await expect(page.getByText('No payments on this date.')).toBeVisible()

  await page.route('**/api/**', (route) => {
    const { pathname } = new URL(route.request().url())
    if (pathname === '/api/students' && route.request().method() === 'GET') {
      return route.fulfill({
        status: 500,
        json: { success: false, data: null, error: { code: 'SERVER_ERROR', message: 'Service temporarily unavailable.' } },
      })
    }
    return route.fallback()
  })
  await page.goto('/students')
  await expect(page.getByText('Something went wrong. Please try again.')).toBeVisible()
})
