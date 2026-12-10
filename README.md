# Student Fee & Due Ledger

Student Fee & Due Ledger is a modular-monolith application for institute branch management, programs, courses, admissions, student ledgers, fee collection, payment reversal, idempotency, Redis-backed reference-data caching, and operational reports.

## Repository layout

```text
backend/     ASP.NET Core Web API, domain, application, infrastructure, migrations, tests
frontend/    React + TypeScript + Vite application
scripts/     k6 load-test scenarios
```

## Technology

- Backend: .NET 10, ASP.NET Core Web API, EF Core, PostgreSQL 17, Npgsql
- Architecture: feature-oriented modular monolith with Clean Architecture boundaries
- Cache: Redis 7 with database fallback for reference data
- Frontend: React 19, TypeScript, Vite, TanStack Query, Axios, React Hook Form, Zod
- Testing: xUnit, WebApplicationFactory, Testcontainers, Vitest, React Testing Library, Playwright, k6

## Prerequisites

- Git
- Docker Engine and Docker Compose
- .NET 10 SDK
- Node.js and npm
- k6 for load testing
- dotnet-ef CLI:

```bash
dotnet tool install --global dotnet-ef
```

## Local setup

Clone the repository and enter it:

```bash
git clone <YOUR_REPOSITORY_URL>
cd <YOUR_PROJECT>
```

From the repository root:

```bash
cp .env.example .env
docker compose up -d postgres redis
```

The Compose file starts PostgreSQL and Redis. The API and frontend are run from source so development seeding, hot reload, and tests remain explicit.

Apply migrations:

```bash
set -a
source .env
set +a
cd backend
dotnet ef database update \
  --project src/StudentFeeLedger.Infrastructure \
  --startup-project src/StudentFeeLedger.API
```

Start the API:

```bash
dotnet run --project src/StudentFeeLedger.API
```

With ASPNETCORE_ENVIRONMENT=Development, the API adds deterministic development data until every mapped entity has at least 10 valid related records. The operation is idempotent and disabled in Testing and Production.

Start the frontend in another terminal:

```bash
cd frontend
npm ci
npm run dev
```

## URLs

- Frontend: <http://localhost:5173>
- API health: <http://localhost:9080/health>
- Liveness: <http://localhost:9080/health/live>
- Readiness: <http://localhost:9080/health/ready>
- Swagger: <http://localhost:9080/swagger>

## Test commands

Backend unit tests:

```bash
cd backend
dotnet test tests/StudentFeeLedger.UnitTests \
  --configuration Release \
  --logger "console;verbosity=normal"
```

Backend integration and concurrency tests. Docker must be running:

```bash
cd backend
dotnet test tests/StudentFeeLedger.IntegrationTests \
  --configuration Release \
  --logger "console;verbosity=normal"
```

Backend build:

```bash
cd backend
dotnet build StudentFeeLedger.slnx --configuration Release
```

Frontend build:

```bash
cd frontend
npm ci
npm run build
```

Frontend unit/component tests:

```bash
cd frontend
npm ci
npm test
```

Frontend browser end-to-end tests (Chromium):

```bash
cd frontend
npm ci
npx playwright install chromium
npm run test:e2e
```

Playwright starts the Vite development server automatically. These browser tests
stub the API at the HTTP boundary to keep admission, payment, reversal, reports,
loading, and error scenarios deterministic. Backend API behavior is covered by
the separate .NET integration tests. Playwright writes its HTML report to
`frontend/playwright-report/` and failure traces/screenshots to
`frontend/test-results/`.

Latest verified local results:

| Suite | Result |
|---|---:|
| Backend unit tests | 33 passed |
| Backend integration/concurrency tests | 9 passed |
| Frontend Vitest tests | 3 passed |
| Frontend Playwright end-to-end tests | 5 passed |

The backend Release build completed with zero warnings and zero errors after
updating the affected package and Testcontainers APIs. Run the commands above
to verify the current checkout before submission. The frontend build succeeded;
Vite still reports its `__dirname` config-loader notice and a bundle-size notice
for the main JavaScript chunk.

## k6 load tests

The scripts are in scripts/load-tests. Discover IDs from a running API:

```bash
curl http://localhost:<BACKEND_PORT>/api/branches
curl http://localhost:<BACKEND_PORT>/api/students
```

Report workload:

```bash
k6 run scripts/load-tests/report-throughput.js \
  -e API_BASE_URL=http://localhost:<BACKEND_PORT>/api \
  -e BRANCH_ID=<BRANCH_ID> \
  -e REPORT_DATE=2026-12-10 \
  -e START_RATE=5 \
  -e TARGET_RATE=20 \
  -e DUE_RATE=10
```

Payment contention workload:

```bash
k6 run scripts/load-tests/payment-contention.js \
  -e API_BASE_URL=http://localhost:<BACKEND_PORT>/api \
  -e BRANCH_ID=<BRANCH_ID> \
  -e STUDENT_ID=<STUDENT_ID> \
  -e AMOUNT=1000 \
  -e RATE=20 \
  -e DURATION=30s
```

Fixed-iteration payment concurrency workload:

```bash
k6 run scripts/load-tests/payment-concurrency.js \
  -e API_BASE_URL=http://localhost:<BACKEND_PORT>/api \
  -e BRANCH_ID=<BRANCH_ID> \
  -e STUDENT_ID=<STUDENT_ID>
```

The payment scenario accepts expected 201 and 422 responses, but fails on unexpected responses and server errors. Use a disposable development database for write-load tests. See scripts/load-tests/README.md for thresholds, environment variables, and interpretation.

Recorded local load-test results:

| Scenario | Load and duration | Requests | Throughput | p95 | p99 | Result |
|---|---|---:|---:|---:|---:|---|
| Daily collection + branch due reports | 20 + 10 iterations/s; 1m45s | 2,624 | 24.99 req/s | 23.77 ms | 34.74 ms | 0 HTTP failures; all checks passed |
| Same-student payment contention | 20 iterations/s; 30s | 601 | 20.01 req/s | 796.52 ms | 1.17 s | 0 HTTP failures; no unexpected responses or server errors |
| Fixed-iteration concurrent payments | 20 VUs; 400 iterations | 400 | 86.54 req/s | 270.39 ms | Not reported | All 400 returned HTTP 422; expected-status checks passed, but k6 `http_req_failed` was 100% |

The fixed-iteration run measured rejected over-due payment requests: it did not
measure successful payment throughput. k6 marks HTTP 422 as a failed HTTP
request by default, even though this script's custom check accepts 422. Read
the custom checks and `http_req_failed` together when interpreting that run.

All results are from one local API process and local Docker services. They are
observations for these specific workloads, not production capacity guarantees.
Capacity depends on hardware, database state, contention, and workload mix.

## Git history and submission documents

The repository preserves its feature-sized commit history. Review it with:

```bash
git log --oneline --decorate --graph
```

- DECISIONS.md: assumptions, trade-offs, and production changes
- AI_USAGE.md: AI tooling, repository rules, assisted areas, mistakes, and human verification

## Production status

This is an assignment implementation with production-oriented transaction, idempotency, reporting, caching, and testing patterns. Admission and payment use async/await for database I/O, but are handled inline in the HTTP request; the API waits for the transaction to complete before returning the final result. No background queue is used. For peak-season bursts, a durable event queue is a possible production improvement to absorb bursts and smooth database work; it does not automatically increase database throughput.

A queued payment would still need the consumer to recheck due and atomically commit the payment and branch receipt counter in PostgreSQL. The UI and API would also need pending states, durable idempotency, safe message retries/deduplication, and failure reconciliation. This introduces eventual consistency and operational complexity, so it should be considered after production-shaped load tests demonstrate a need. The queue-based approach is documented as a future option in [DECISIONS.md](DECISIONS.md); it is not implemented in this assignment.

Before production use, add authentication/RBAC, audit identity, controlled migration deployment, backup and recovery procedures, observability, secret management, rate limiting, and production-sized load testing. See DECISIONS.md.
