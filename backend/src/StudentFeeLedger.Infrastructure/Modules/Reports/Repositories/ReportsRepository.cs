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

        var payments = await _dbContext.Payments
            .AsNoTracking()
            .Where(p => p.BranchId == branchId && p.PaidAt >= startUtc && p.PaidAt < endUtc)
            .OrderBy(p => p.PaidAt)
            .Select(p => new DailyCollectionPaymentDto(
                p.Id,
                p.ReceiptNumber,
                p.Enrollment.Student.FullName,
                p.Enrollment.Student.StudentCode,
                p.Amount,
                p.PaymentMethod,
                p.PaidAt))
            .ToListAsync(cancellationToken);

        var reversals = await _dbContext.PaymentReversals
            .AsNoTracking()
            .Where(r => r.Payment.BranchId == branchId && r.ReversedAt >= startUtc && r.ReversedAt < endUtc)
            .OrderBy(r => r.ReversedAt)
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

        var totalPayments = payments.Sum(p => p.Amount);
        var totalReversals = reversals.Sum(r => r.Amount);

        return new DailyCollectionReportDto(
            branch.Id,
            branch.Name,
            dateString,
            totalPayments,
            totalReversals,
            totalPayments - totalReversals,
            payments,
            reversals);
    }
}
