# Engineering Decisions

This document records decisions made where the assignment specification was intentionally open-ended, together with the trade-offs and production implications.

## Scope and architecture

### Modular monolith

The backend is organized by business capability—Admin, Admission, Students, Payments, and Reports—inside one deployable ASP.NET Core application. Each capability keeps its domain, application, and infrastructure responsibilities explicit.

This keeps deployment and local setup simple for the assignment while preserving boundaries that can later be extracted if operationally justified. A microservice split now would add distributed-transaction, deployment, and observability complexity without a demonstrated scaling requirement.

### Clean dependency direction

Domain entities do not depend on ASP.NET Core or EF Core. Application services own use-case orchestration and DTO contracts. Infrastructure implements persistence and cache interfaces. Controllers remain thin and are not responsible for financial rules.

### Authentication scope

The assignment describes branch selection but does not specify identity or authorization. The branch selector is therefore treated as operational context, not as a security boundary. Production requires authentication, role-based access control, branch authorization, and cashier identity audit fields.

## Financial and ledger decisions

### Money and due calculation

Amounts are whole Taka stored as PostgreSQL BIGINT and C# long. Percentages use decimal. The ledger due is:

Due = TotalPayable - Sum(valid payments)

Reversed payments are excluded from valid payments. This makes reversal auditable without mutating the original financial event.

### Historical snapshots

EnrollmentCourse stores course name and fee snapshots. Updating a course fee therefore does not rewrite an existing student ledger.

### Discounts

Course-level discounts use a largest-remainder allocation so allocated whole-Taka discounts sum exactly to the enrollment discount.

### Transactions and concurrency

Payment creation uses a PostgreSQL transaction, row-level locking, and a consistent lock order. Receipt counters are allocated in the same transaction as the payment insert, preventing duplicate or partially allocated receipts across API instances.

### Idempotency

Payment idempotency uses a unique key/scope constraint, atomic INSERT ... ON CONFLICT, and row locking for concurrent retries. An identical retry returns the stored response; a payload mismatch is rejected as a conflict.

## Reporting and performance

### Bangladesh calendar dates

The API stores timestamps in UTC and converts an Asia/Dhaka calendar date into a half-open UTC range. This avoids ambiguous end-of-day comparisons and handles timezone boundaries consistently.

### Report query strategy

Daily collection and branch due reports use projection-oriented SQL, selective predicates, indexes, and database-side aggregation. The branch daily report returns paginated detail while calculating totals in the same query shape, reducing application-side materialization and avoidable database round trips.

The trade-off is more explicit PostgreSQL-specific SQL and more responsibility for SQL regression testing. The benefit is predictable report performance and smaller response payload construction.

### Redis

Redis caches reference data such as branches, programs, and courses. Financial balances remain database-authoritative. Cache failures fall back to PostgreSQL so Redis is not a correctness dependency.

## Development data and environments

The API seeds deterministic development data only when the host environment is Development. It tops every mapped entity up to at least 10 rows while preserving existing rows and relationships. Repeated startup is idempotent.

Testing uses isolated Testcontainers databases and does not use demo seed data. Production skips the seeder completely. Schema creation remains a migration/deployment responsibility.

This choice makes a fresh clone easy to demonstrate while preventing accidental demo records in production. A production system would use controlled fixtures or a separate data provisioning job instead.

## Testing and verification

The repository includes:

- Unit tests for domain/application behavior.
- WebApplicationFactory integration tests.
- PostgreSQL/Redis Testcontainers tests.
- Concurrency and idempotency tests.
- Frontend Vitest and React Testing Library tests.
- k6 report and payment workload scripts.

The latest local verification was 33 unit tests, 9 integration/concurrency tests, and 3 frontend tests passing. Local k6 runs measured at least 25 combined report requests/second and 20 payment requests/second on the test machine; these are observed lower bounds, not production capacity guarantees.

## Known trade-offs and limitations

- Authentication and authorization are out of assignment scope.
- The current deployment is a modular monolith rather than microservices.
- Admission and payment use async/await for database I/O, but each command is processed inline in its originating HTTP request: the API waits for the database transaction to finish before returning the final result. No background queue is used. For peak-season bursts, a durable queue is a production scaling option to absorb bursts and smooth database workload. It can shorten request acceptance time, but does not by itself increase database transaction throughput.
- A queued payment must remain pending until a consumer rechecks the current due and commits the payment, reversal, and branch receipt counter in one PostgreSQL transaction. Keep the database locks and uniqueness constraints as the final correctness boundary; partition or serialize work by enrollment/student where practical. Preserve the gapless receipt requirement by updating the counter in the same transaction as the payment and acknowledge the message only after commit.
- Queued admission/payment workflows would need a pending status in the API and UI, durable idempotency, an outbox/inbox or equivalent delivery guarantee, safe retries and deduplication, dead-letter handling, and reconciliation/monitoring. The user experience becomes eventually consistent, and a queue adds operational complexity. This change is a considered production option, not part of the current implementation; it should follow a measured need from production-shaped load tests.
- Reports are optimized for the current PostgreSQL schema; very large datasets should be re-profiled using production-shaped data and EXPLAIN ANALYZE.
- The local load test uses one API process and local Docker services; it does not yet represent a distributed, horizontally scaled production environment.
- Database migrations must be validated in a clean database as part of release automation; a development seed must never be used as a migration substitute.

## Production changes

Before production deployment, I would add:

1. OIDC/JWT authentication, RBAC, branch-level authorization, and immutable audit attribution.
2. Secret management, HTTPS, security headers, rate limiting, request-size limits, and stricter CORS.
3. CI migration validation against a clean PostgreSQL instance and an approved migration rollout process.
4. Automated backups, point-in-time recovery, high availability, and restore drills.
5. OpenTelemetry traces/metrics, structured audit logs, alerting, and dashboards.
6. Outbox/background processing for reliable external side effects.
7. Production-shaped k6 tests with multiple API instances, realistic student distributions, connection-pool sizing, and database monitoring.
8. If measured peak bursts require it, introduce durable queue-backed admission and payment command processing with pending UI states, per-enrollment serialization, idempotent consumers, and transactional database enforcement of due and receipt invariants.


## AI-assisted engineering governance

The repository-level agent rules in AGENTS.md were supplied as engineering constraints. They required feature-oriented ownership, Clean Architecture dependency direction, thin controllers, explicit DTOs, UTC timestamps, decimal financial calculations, cancellation-token propagation, deliberate indexes, concurrency protection, tests, and verification before reporting completion.

The user made the system-level architecture and optimization decisions. The AI agent applied those rules feature by feature and surfaced trade-offs for review; it did not treat AI output as an authority over repository requirements or production safety.
