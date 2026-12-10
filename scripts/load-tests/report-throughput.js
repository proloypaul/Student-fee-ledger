import http from 'k6/http'
import { check, fail } from 'k6'
import { Counter, Rate } from 'k6/metrics'

const reportErrors = new Counter('report_errors')
const reportChecks = new Rate('report_check_failures')

export const options = {
  scenarios: {
    daily_collection: {
      executor: 'ramping-arrival-rate',
      startRate: Number(__ENV.START_RATE || 5),
      timeUnit: '1s',
      preAllocatedVUs: Number(__ENV.PREALLOCATED_VUS || 20),
      maxVUs: Number(__ENV.MAX_VUS || 100),
      stages: [
        { target: Number(__ENV.TARGET_RATE || 20), duration: '30s' },
        { target: Number(__ENV.TARGET_RATE || 20), duration: '60s' },
        { target: 0, duration: '15s' },
      ],
      exec: 'dailyCollection',
    },
    branch_due: {
      executor: 'constant-arrival-rate',
      rate: Number(__ENV.DUE_RATE || 10),
      timeUnit: '1s',
      duration: '90s',
      preAllocatedVUs: Number(__ENV.PREALLOCATED_VUS || 20),
      maxVUs: Number(__ENV.MAX_VUS || 100),
      exec: 'branchDue',
      startTime: '15s',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<1000', 'p(99)<2000'],
    report_check_failures: ['rate==0'],
    report_errors: ['count==0'],
  },
}

const BASE_URL = __ENV.API_BASE_URL || 'http://localhost:8080/api'
const BRANCH_ID = __ENV.BRANCH_ID
const REPORT_DATE = __ENV.REPORT_DATE

export function setup() {
  if (!BRANCH_ID || !REPORT_DATE) {
    fail('Set BRANCH_ID and REPORT_DATE=YYYY-MM-DD before running this test')
  }
  return { branchId: BRANCH_ID, reportDate: REPORT_DATE }
}

function recordReportCheck(response, expectedField) {
  const ok = check(response, {
    'status is 200': (r) => r.status === 200,
    'response is successful': (r) => {
      try { return r.json('success') === true && r.json(`data.${expectedField}`) !== undefined } catch { return false }
    },
  })
  reportCheckFailures(ok)
  if (!ok) reportErrors.add(1)
}

function reportCheckFailures(ok) {
  reportChecks.add(!ok)
}

export function dailyCollection(data) {
  const response = http.get(
    `${BASE_URL}/branches/${data.branchId}/collections?date=${data.reportDate}&page=1&pageSize=50`,
    { tags: { endpoint: 'daily_collection' } },
  )
  recordReportCheck(response, 'totalPayments')
}

export function branchDue(data) {
  const response = http.get(
    `${BASE_URL}/branches/${data.branchId}/due-report`,
    { tags: { endpoint: 'branch_due' } },
  )
  recordReportCheck(response, 'totalDue')
}
