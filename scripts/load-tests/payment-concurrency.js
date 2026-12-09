import http from 'k6/http';
import { check } from 'k6';
import { Counter } from 'k6/metrics';

const unprocessableErrors = new Counter('http_422_responses');
const conflictErrors = new Counter('http_409_responses');

export const options = {
  scenarios: {
    concurrent_payments: {
      executor: 'shared-iterations',
      vus: 20,
      iterations: 100,
      maxDuration: '30s',
    },
  },
};

const BASE_URL = __ENV.API_BASE_URL || 'http://localhost:8080/api';
const STUDENT_ID = __ENV.STUDENT_ID || '';
const BRANCH_ID = __ENV.BRANCH_ID || '';

export default function () {
  if (!STUDENT_ID || !BRANCH_ID) {
    const res = http.get(`${BASE_URL}/students?page=1&pageSize=10`);
    check(res, { 'student list 200': (r) => r.status === 200 });
    return;
  }

  const payload = JSON.stringify({
    branchId: BRANCH_ID,
    amount: 1000,
    idempotencyKey: `k6-${__VU}-${__ITER}-${Date.now()}`,
  });

  const res = http.post(`${BASE_URL}/students/${STUDENT_ID}/payments`, payload, {
    headers: { 'Content-Type': 'application/json' },
  });

  if (res.status === 422) unprocessableErrors.add(1);
  if (res.status === 409) conflictErrors.add(1);

  check(res, {
    'expected status (201 or 422)': (r) => r.status === 201 || r.status === 422,
  });
}
