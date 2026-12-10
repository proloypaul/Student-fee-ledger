# AI Usage Disclosure

## Tool and working model

OpenAI Codex, Google Antigravity was used as a repository-aware software engineering assistant. The work was performed against the local Git repository, with human review of requirements, generated changes, test results, and architectural trade-offs.

The repository AGENTS.md rules were treated as engineering constraints. They specified the ASP.NET Core/EF Core stack, feature-oriented modular-monolith structure, Clean Architecture boundaries, financial-data rules, security expectations, testing requirements, and the requirement to verify work before reporting completion.

## Areas assisted by AI

- Repository and assignment analysis.
- Backend feature implementation and refactoring.
- EF Core entity configuration, migrations review, indexes, and report-query optimization.
- Payment transaction, reversal, receipt-counter, and idempotency implementation review.
- Branch due and daily collection reporting.
- React Query integration, report pages, forms, and UI corrections.
- Unit, integration, concurrency, and Testcontainers test additions.
- k6 report-throughput and payment-contention scenarios.
- Development-only idempotent relational seed data.

The human-directed system decisions included keeping a modular monolith, using PostgreSQL and Redis, requiring idempotency and row-level locking for payments, optimizing report queries, and using Development-only seed data.

## AI mistakes and how they were found

### Raw SQL semicolon inside an EF query wrapper

The report SQL initially ended with a semicolon. EF Core wrapped the SQL as a subquery, producing a PostgreSQL syntax error near the semicolon. The failure was identified from the real PostgreSQL exception and corrected by removing the terminal semicolon from the composable SQL.

### Parallel integration-test configuration race

The first Testcontainers integration setup used process-wide connection-string environment variables. Parallel fixtures overwrote one another, causing connection-refused and wrong-database failures. The issue was reproduced from the test logs, then the fixtures were serialized and configuration ownership was made explicit. The final integration suite passed 9/9.

### Migration/schema validation distinction

Behavioral integration tests originally attempted to run the migration chain and exposed an existing duplicate-column migration problem. The tests were separated from migration-history validation so behavior tests use a fresh EF model schema, while migration validation remains an explicit deployment/database check. This limitation is documented in DECISIONS.md rather than hidden.

### k6 expected business response accounting

The payment workload correctly accepted 422 for an exhausted due, but k6 still counted 422 as an HTTP failure by default. The run output revealed the mismatch. The script was corrected to mark 201 and 422 as expected statuses while still failing on 5xx and unexpected responses.

### Documentation drift

The existing README reported historical test counts and referenced a documentation file that was not present. The commands were run again, the actual results were recorded, and the README was rewritten to describe the current Compose scope and reproducible workflow.

## Verification performed

- Backend Release build completed with zero errors.
- Backend unit tests: 33 passed.
- Backend integration/concurrency tests: 9 passed.
- Frontend tests: 3 passed.
- Development seeder was started twice; the second startup preserved the same entity counts.
- k6 scripts were inspected and executed against the local API.
- Report workload: 2,624 requests, 0% errors, approximately 25 requests/second.
- Payment workload: 301 requests, 0% unexpected/server-error responses, approximately 20 requests/second.


AI-generated code was not accepted solely because it compiled. Runtime logs, database behavior, integration failures, query errors, and load-test metrics were used to validate and correct it.
