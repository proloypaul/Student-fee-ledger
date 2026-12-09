# Architectural Decisions

## 1. Modular Monolith with Clean Architecture
- **Domain**: Pure C# entities, value objects, and domain exceptions with zero external dependencies.
- **Application**: Use cases, DTOs, interfaces (`ICacheService`), and standardized `ApiResponse<T>` envelope.
- **Infrastructure**: EF Core (`ApplicationDbContext` with Npgsql) and Redis (`RedisCacheService` with `StackExchange.Redis`).
- **API**: Thin controllers, `GlobalExceptionHandler` (`IExceptionHandler`), Serilog, Swagger, and health checks.

## 2. Standardized API Response Format
All API endpoints return `ApiResponse<T>` with `success`, `data`, `error`, `traceId`, and `timestamp` to ensure consistent client-side error handling.

## 3. Environment Configuration
Database and Redis connections are injected via configuration (`ConnectionStrings__DefaultConnection`, `Redis__ConnectionString`) with separate `appsettings.{Environment}.json` profiles for `Development`, `Testing`, and `Production`.

## 4. Course-Wise Discount Allocation
Course-wise discounts are allocated proportionally in whole Taka (`long`) using the **largest-remainder method**:
1. Compute total discount with `Math.Round(TotalFee * DiscountPercent / 100m, 0, MidpointRounding.AwayFromZero)`.
2. For each course, compute `floor(CourseFee * TotalDiscount / TotalFee)` and track the fractional remainder.
3. Distribute any remaining Taka one-by-one in descending order of remainder (tie-breaking by original course order) so the sum of course discounts always equals `TotalDiscount`.

## 5. Global Branch Selector
The header branch selector in the React UI is an **operational context selector** (choosing which branch counter is collecting payments or viewing reports), **not a security boundary**, as authentication is explicitly out of scope for this assignment.

## 6. Branch Due Report
- The branch due report is implemented in the existing Reports module at `GET /api/branches/{branchId}/due-report`.
- It aggregates enrollment balances by program in PostgreSQL and returns only summary rows; student and payment histories are not loaded into application memory.
- Valid payments exclude reversed payments, and the report supports multiple enrollments per student while counting distinct students at branch level.
- The `(BranchId, ProgramId)` enrollment index supports the branch/program grouping query.
