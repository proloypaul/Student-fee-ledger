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
