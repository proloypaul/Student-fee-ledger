using Microsoft.EntityFrameworkCore;
using StudentFeeLedger.Application.Modules.Reports.DTOs;
using StudentFeeLedger.Application.Modules.Reports.Interfaces;
using StudentFeeLedger.Infrastructure.Persistence;

namespace StudentFeeLedger.Infrastructure.Modules.Reports.Repositories;

public sealed class ReportsRepository : IReportsRepository
{
    private readonly ApplicationDbContext _dbContext;

    public ReportsRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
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
        var branch = await _dbContext.Branches
            .AsNoTracking()
            .Where(b => b.Id == branchId)
            .Select(b => new { b.Id, b.Name })
            .FirstOrDefaultAsync(cancellationToken);

        if (branch is null)
        {
            return null;
        }

        var paymentsQuery = _dbContext.Payments
            .AsNoTracking()
            .Where(p => p.BranchId == branchId && p.PaidAt >= startUtc && p.PaidAt < endUtc);

        var reversalsQuery = _dbContext.PaymentReversals
            .AsNoTracking()
            .Where(r => r.Payment.BranchId == branchId && r.ReversedAt >= startUtc && r.ReversedAt < endUtc);

        var totalPayments = await paymentsQuery.SumAsync(p => (long?)p.Amount, cancellationToken) ?? 0L;
        var totalPaymentsCount = await paymentsQuery.CountAsync(cancellationToken);

        var totalReversals = await reversalsQuery.SumAsync(r => (long?)r.Payment.Amount, cancellationToken) ?? 0L;
        var totalReversalsCount = await reversalsQuery.CountAsync(cancellationToken);

        var payments = await paymentsQuery
            .OrderBy(p => p.PaidAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new DailyCollectionPaymentDto(
                p.Id,
                p.ReceiptNumber,
                p.Enrollment.Student.FullName,
                p.Enrollment.Student.StudentCode,
                p.Amount,
                p.PaymentMethod,
                p.PaidAt))
            .ToListAsync(cancellationToken);

        var reversals = await reversalsQuery
            .OrderBy(r => r.ReversedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new DailyCollectionReversalDto(
                r.Id,
                r.PaymentId,
                r.Payment.ReceiptNumber,
                r.Payment.Enrollment.Student.FullName,
                r.Payment.Enrollment.Student.StudentCode,
                r.Payment.Amount,
                r.Reason,
                r.ReversedAt))
            .ToListAsync(cancellationToken);

        return new DailyCollectionReportDto(
            branch.Id,
            branch.Name,
            dateString,
            totalPayments,
            totalReversals,
            totalPayments - totalReversals,
            page,
            pageSize,
            totalPaymentsCount,
            totalReversalsCount,
            payments,
            reversals);
    }
}
