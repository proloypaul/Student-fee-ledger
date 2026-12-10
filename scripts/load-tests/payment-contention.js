import http from 'k6/http'
import { check, fail } from 'k6'
import { Counter, Rate } from 'k6/metrics'

const unexpectedResponses = new Counter('unexpected_payment_responses')
const paymentChecks = new Rate('payment_check_failures')

export const options = {
  scenarios: {
    same_student_contention: {
      executor: 'constant-arrival-rate',
      rate: Number(__ENV.RATE || 20),
      timeUnit: '1s',
      duration: __ENV.DURATION || '60s',
      preAllocatedVUs: Number(__ENV.PREALLOCATED_VUS || 30),
      maxVUs: Number(__ENV.MAX_VUS || 150),
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<1500', 'p(99)<3000'],
    payment_check_failures: ['rate==0'],
    unexpected_payment_responses: ['count==0'],
  },
}

const BASE_URL = __ENV.API_BASE_URL || 'http://localhost:9080/api'
const BRANCH_ID = __ENV.BRANCH_ID
const STUDENT_ID = __ENV.STUDENT_ID
const AMOUNT = Number(__ENV.AMOUNT || 1000)

http.setResponseCallback(http.expectedStatuses(201, 422))

export function setup() {
  if (!BRANCH_ID || !STUDENT_ID) {
    fail('Set BRANCH_ID and STUDENT_ID before running this test')
  }
  return { branchId: BRANCH_ID, studentId: STUDENT_ID }
}

export default function (data) {
  const response = http.post(
    `${BASE_URL}/students/${data.studentId}/payments`,
    JSON.stringify({
      branchId: data.branchId,
      amount: AMOUNT,
      idempotencyKey: `k6-contention-${__VU}-${__ITER}-${Date.now()}`,
      paymentMethod: 'Cash',
    }),
    { headers: { 'Content-Type': 'application/json' }, tags: { endpoint: 'payment' } },
  )

  const ok = check(response, {
    'status is 201 or 422': (r) => r.status === 201 || r.status === 422,
    'no server error': (r) => r.status < 500,
  })
  paymentChecks.add(!ok)
  if (!ok) unexpectedResponses.add(1)
}
