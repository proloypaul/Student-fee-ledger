# k6 load tests

These scripts require a running API and existing test data. They do not create
branches, students, or payments automatically.

## Report throughput

```bash
k6 run scripts/load-tests/report-throughput.js \
  -e API_BASE_URL=http://localhost:9080/api \
  -e BRANCH_ID=<branch-guid> \
  -e REPORT_DATE=2026-12-10 \
  -e TARGET_RATE=20 \
  -e DUE_RATE=10
```

This tests daily collection and branch due report requests concurrently using
arrival-rate scenarios. It reports p95/p99 latency, failed requests, and
response-shape failures.

## Payment contention

```bash
k6 run scripts/load-tests/payment-contention.js \
  -e API_BASE_URL=http://localhost:9080/api \
  -e BRANCH_ID=<branch-guid> \
  -e STUDENT_ID=<student-guid> \
  -e RATE=20 \
  -e DURATION=60s
```

Expected statuses are `201 Created` or `422 Unprocessable Entity`. A 422 is
expected after the student's due is exhausted; 5xx responses indicate a
correctness or capacity problem.

## Interpreting capacity

Run the test at increasing arrival rates, for example 5, 10, 20, 40, and 80
requests/second. The sustainable rate is the highest level where:

- HTTP failure rate remains below 1%.
- p95 and p99 latency remain within the chosen SLO.
- PostgreSQL CPU, connections, locks, and disk I/O remain healthy.
- No payment overpayment, duplicate receipt, or unexpected 5xx result occurs.

Do not report a fixed requests-per-minute capacity from a single run. Capacity
depends on database size, branch contention, hardware, and the ratio of report
reads to payment writes.
