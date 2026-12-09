using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using StudentFeeLedger.Application.Modules.Reports.DTOs;
using StudentFeeLedger.Application.Modules.Reports.Interfaces;
using StudentFeeLedger.Infrastructure.Persistence;

namespace StudentFeeLedger.Infrastructure.Modules.Reports.Repositories;

public sealed class ReportsRepository : IReportsRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly ApplicationDbContext _dbContext;

    public ReportsRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<BranchDueReportDto?> GetBranchDueReportAsync(
        Guid branchId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            WITH branch AS (
                SELECT "Id" AS "BranchId", "Name" AS "BranchName"
                FROM branches
                WHERE "Id" = @branchId
            ),
            enrollment_totals AS (
                SELECT
                    e."ProgramId",
                    pr."Name" AS "ProgramName",
                    COUNT(DISTINCT e."StudentId")::integer AS "StudentCount",
                    COALESCE(SUM(e."TotalPayable"), 0)::bigint AS "TotalPayable"
                FROM enrollments e
                INNER JOIN programs pr ON pr."Id" = e."ProgramId"
                WHERE e."BranchId" = @branchId
                GROUP BY e."ProgramId", pr."Name"
            ),
            payment_totals AS (
                SELECT
                    e."ProgramId",
                    COALESCE(SUM(p."Amount"), 0)::bigint AS "PaidAmount"
                FROM payments p
                INNER JOIN enrollments e ON e."Id" = p."EnrollmentId"
                LEFT JOIN payment_reversals r ON r."PaymentId" = p."Id"
                WHERE e."BranchId" = @branchId
                  AND r."Id" IS NULL
                GROUP BY e."ProgramId"
            ),
            program_rows AS (
                SELECT
                    et."ProgramId",
                    et."ProgramName",
                    et."StudentCount",
                    et."TotalPayable" - COALESCE(pt."PaidAmount", 0)::bigint AS "TotalDue"
                FROM enrollment_totals et
                LEFT JOIN payment_totals pt ON pt."ProgramId" = et."ProgramId"
            ),
            branch_totals AS (
                SELECT
                    COUNT(DISTINCT e."StudentId")::integer AS "TotalStudents"
                FROM enrollments e
                WHERE e."BranchId" = @branchId
            ),
            due_totals AS (
                SELECT COALESCE(SUM(pr."TotalDue"), 0)::bigint AS "TotalDue"
                FROM program_rows pr
            ),
            program_summary AS (
                SELECT COALESCE(
                    jsonb_agg(
                        jsonb_build_object(
                            'programId', pr."ProgramId",
                            'programName', pr."ProgramName",
                            'studentCount', pr."StudentCount",
                            'totalDue', pr."TotalDue"
                        )
                        ORDER BY pr."TotalDue" DESC, pr."ProgramName"
                    ) FILTER (WHERE pr."ProgramId" IS NOT NULL),
                    '[]'::jsonb
                )::text AS "ProgramsJson"
                FROM program_rows pr
            )
            SELECT
                b."BranchId",
                b."BranchName",
                bt."TotalStudents",
                dt."TotalDue",
                ps."ProgramsJson"
            FROM branch b
            CROSS JOIN branch_totals bt
            CROSS JOIN due_totals dt
            CROSS JOIN program_summary ps
            """;

        var row = await _dbContext.Database
            .SqlQueryRaw<BranchDueReportQueryRow>(
                sql,
                new NpgsqlParameter("branchId", branchId))
            .SingleOrDefaultAsync(cancellationToken);

        if (row is null)
        {
            return null;
        }

        return new BranchDueReportDto(
            row.BranchId,
            row.BranchName,
            row.TotalStudents,
            row.TotalDue,
            JsonSerializer.Deserialize<IReadOnlyList<BranchDueProgramDto>>(
                row.ProgramsJson,
                JsonOptions) ?? []);
    }

    public async Task<DailyCollectionReportDto?> GetDailyCollectionAsync(
        Guid branchId,
        DateTimeOffset startUtc,
        DateTimeOffset endUtc,
        string dateString,
        int page = 1,
        int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            WITH branch AS (
                SELECT "Id" AS "BranchId", "Name" AS "BranchName"
                FROM branches
                WHERE "Id" = @branchId
            ),
            payment_rows AS (
                SELECT
                    p."Id",
                    p."ReceiptNumber",
                    s."FullName" AS "StudentName",
                    s."StudentCode",
                    p."Amount",
                    p."PaymentMethod",
                    p."PaidAt"
                FROM payments p
                INNER JOIN enrollments e ON e."Id" = p."EnrollmentId"
                INNER JOIN students s ON s."Id" = e."StudentId"
                WHERE p."BranchId" = @branchId
                  AND p."PaidAt" >= @startUtc
                  AND p."PaidAt" < @endUtc
            ),
            reversal_rows AS (
                SELECT
                    r."Id",
                    r."PaymentId",
                    p."ReceiptNumber",
                    s."FullName" AS "StudentName",
                    s."StudentCode",
                    p."Amount",
                    r."Reason",
                    r."ReversedAt"
                FROM payment_reversals r
                INNER JOIN payments p ON p."Id" = r."PaymentId"
                INNER JOIN enrollments e ON e."Id" = p."EnrollmentId"
                INNER JOIN students s ON s."Id" = e."StudentId"
                WHERE p."BranchId" = @branchId
                  AND r."ReversedAt" >= @startUtc
                  AND r."ReversedAt" < @endUtc
            ),
            payment_summary AS (
                SELECT
                    COALESCE(SUM("Amount"), 0)::bigint AS "TotalPayments",
                    COUNT(*)::integer AS "TotalPaymentsCount"
                FROM payment_rows
            ),
            reversal_summary AS (
                SELECT
                    COALESCE(SUM("Amount"), 0)::bigint AS "TotalReversals",
                    COUNT(*)::integer AS "TotalReversalsCount"
                FROM reversal_rows
            ),
            payment_page AS (
                SELECT COALESCE(
                    jsonb_agg(
                        jsonb_build_object(
                            'paymentId', x."Id",
                            'receiptNumber', x."ReceiptNumber",
                            'studentName', x."StudentName",
                            'studentCode', x."StudentCode",
                            'amount', x."Amount",
                            'paymentMethod', x."PaymentMethod",
                            'receivedAt', x."PaidAt"
                        )
                        ORDER BY x."PaidAt", x."Id"
                    ),
                    '[]'::jsonb
                )::text AS "PaymentsJson"
                FROM (
                    SELECT *
                    FROM payment_rows
                    ORDER BY "PaidAt", "Id"
                    OFFSET @offset
                    LIMIT @pageSize
                ) x
            ),
            reversal_page AS (
                SELECT COALESCE(
                    jsonb_agg(
                        jsonb_build_object(
                            'reversalId', x."Id",
                            'paymentId', x."PaymentId",
                            'receiptNumber', x."ReceiptNumber",
                            'studentName', x."StudentName",
                            'studentCode', x."StudentCode",
                            'amount', x."Amount",
                            'reason', x."Reason",
                            'reversedAt', x."ReversedAt"
                        )
                        ORDER BY x."ReversedAt", x."Id"
                    ),
                    '[]'::jsonb
                )::text AS "ReversalsJson"
                FROM (
                    SELECT *
                    FROM reversal_rows
                    ORDER BY "ReversedAt", "Id"
                    OFFSET @offset
                    LIMIT @pageSize
                ) x
            )
            SELECT
                b."BranchId",
                b."BranchName",
                ps."TotalPayments",
                ps."TotalPaymentsCount",
                rs."TotalReversals",
                rs."TotalReversalsCount",
                pp."PaymentsJson",
                rp."ReversalsJson"
            FROM branch b
            CROSS JOIN payment_summary ps
            CROSS JOIN reversal_summary rs
            CROSS JOIN payment_page pp
            CROSS JOIN reversal_page rp
            """;

        var row = await _dbContext.Database
            .SqlQueryRaw<DailyCollectionReportQueryRow>(
                sql,
                new NpgsqlParameter("branchId", branchId),
                new NpgsqlParameter("startUtc", startUtc),
                new NpgsqlParameter("endUtc", endUtc),
                new NpgsqlParameter("offset", (page - 1) * pageSize),
                new NpgsqlParameter("pageSize", pageSize))
            .SingleOrDefaultAsync(cancellationToken);

        if (row is null)
        {
            return null;
        }

        return new DailyCollectionReportDto(
            row.BranchId,
            row.BranchName,
            dateString,
            row.TotalPayments,
            row.TotalReversals,
            row.TotalPayments - row.TotalReversals,
            page,
            pageSize,
            row.TotalPaymentsCount,
            row.TotalReversalsCount,
            JsonSerializer.Deserialize<IReadOnlyList<DailyCollectionPaymentDto>>(
                row.PaymentsJson,
                JsonOptions) ?? [],
            JsonSerializer.Deserialize<IReadOnlyList<DailyCollectionReversalDto>>(
                row.ReversalsJson,
                JsonOptions) ?? []);
    }

    private sealed class BranchDueReportQueryRow
    {
        public Guid BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public long TotalDue { get; set; }
        public string ProgramsJson { get; set; } = "[]";
    }

    private sealed class DailyCollectionReportQueryRow
    {
        public Guid BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public long TotalPayments { get; set; }
        public int TotalPaymentsCount { get; set; }
        public long TotalReversals { get; set; }
        public int TotalReversalsCount { get; set; }
        public string PaymentsJson { get; set; } = "[]";
        public string ReversalsJson { get; set; } = "[]";
    }
}
