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
- Testing: xUnit, WebApplicationFactory, Testcontainers, Vitest, React Testing Library, k6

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

- Frontend: <http://localhost:<FRONTEND_PORT>>
- API health: <http://localhost:<BACKEND_PORT>/health>
- Liveness: <http://localhost:<BACKEND_PORT>/health/live>
- Readiness: <http://localhost:<BACKEND_PORT>/health/ready>
- Swagger: <http://localhost:<BACKEND_PORT>/swagger>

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

Frontend tests:

```bash
cd frontend
npm ci
npx vitest run --reporter=verbose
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

Latest verified local results:

| Suite | Result |
|---|---:|
| Backend unit tests | 33 passed |
| Backend integration/concurrency tests | 9 passed |
| Frontend Vitest tests | 3 passed |

Builds complete without errors. The backend build currently reports a System.Security.Cryptography.Pkcs vulnerability warning and obsolete Testcontainers builder warnings.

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

The payment scenario accepts expected 201 and 422 responses, but fails on unexpected responses and server errors. Use a disposable development database for write-load tests. See scripts/load-tests/README.md for thresholds, environment variables, and interpretation.

## Git history and submission documents

The implementation was developed in feature-sized commits:

bash ```
1. Project Initialization & Core Infrastructure
7530532 — Scaffold project structure with .NET backend, React frontend, and infrastructure configuration.
eaa0b1a — Implement core domain entities, database configurations, and initial migration.
1b2c3f4 — Refactor database and Redis connections with resilience and error handling.
2. Admin & Academic Management
1c521e9 — Implement admin module with branches, courses, and programs management APIs.
dcbaefe — Modularize AdminSetupPage components and queries.
3. Student Admission & Ledger Management
dc87bf0 — Implement student admission workflow with course-wise discount allocation and unit tests.
767c05a — Implement student ledger management and frontend views.
6923806 — Update default student sorting to createdAt descending.
4. Payment Management
58be3bf — Implement payment processing module and API endpoints.
2c9b872 — Add payment reversal functionality to backend and frontend.
cbd404a — Add idempotency support for student admissions and pagination for daily collection reports.
5. Reporting & Analytics
b30bd92 — Implement daily collection report module for backend and frontend.
7e387c7 — Add branch due report API endpoint and UI page.
bb014ea — Optimize reports repository queries using raw SQL and JSON aggregation.
6. Application Architecture & Performance
9fd5429 — Integrate Redis caching layer into admin service.
461cc04 — Add global branch selection context and application layout shell.
555105a — Integrate BranchContext into AdmissionPage and DailyCollectionPage.
7. Testing & Quality Assurance
e2ae506 — Add payment concurrency integration tests and load test script.
49278b0 — Add integration tests for reports and load test scripts.
8. Database Seeding & Development Experience
ab5a2d2 — Enhance database seeder with development-only environment checks and robust bulk data generation.
9. Branch Integration
a2b4075 — Merge pull request #7 from proloypaul/test-code, integrating testing and load-testing improvements into the development branch.

Development Branch: development

```

```bash
git log --oneline --decorate --graph
```

- DECISIONS.md: assumptions, trade-offs, and production changes
- AI_USAGE.md: AI tooling, repository rules, assisted areas, mistakes, and human verification

## Production status

This is an assignment implementation with production-oriented transaction, idempotency, reporting, caching, and testing patterns. Before production use, add authentication/RBAC, audit identity, controlled migration deployment, backup and recovery procedures, observability, secret management, rate limiting, and production-sized load testing. See DECISIONS.md.
