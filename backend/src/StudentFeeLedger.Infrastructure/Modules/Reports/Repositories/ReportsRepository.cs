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

    public async Task<BranchDueReportDto?> GetBranchDueReportAsync(
        Guid branchId,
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

        var enrollments = _dbContext.Enrollments
            .AsNoTracking()
            .Where(e => e.BranchId == branchId);

        // Keep both aggregates simple and independently translatable by EF Core.
        // The result sets contain one row per program, not one row per payment.
        var programTotals = await enrollments
            .GroupBy(enrollment => new
            {
                enrollment.ProgramId,
                ProgramName = enrollment.Program.Name
            })
            .Select(group => new
            {
                group.Key.ProgramId,
                group.Key.ProgramName,
                StudentCount = group.Select(enrollment => enrollment.StudentId).Distinct().Count(),
                TotalPayable = group.Sum(enrollment => enrollment.TotalPayable)
            })
            .ToListAsync(cancellationToken);

        var paidTotals = await _dbContext.Payments
            .AsNoTracking()
            .Where(payment => payment.Enrollment.BranchId == branchId && payment.Reversal == null)
            .GroupBy(payment => new
            {
                payment.Enrollment.ProgramId,
                ProgramName = payment.Enrollment.Program.Name
            })
            .Select(group => new
            {
                group.Key.ProgramId,
                PaidAmount = group.Sum(payment => payment.Amount)
            })
            .ToListAsync(cancellationToken);

        var paidByProgram = paidTotals.ToDictionary(row => row.ProgramId, row => row.PaidAmount);
        var programRows = programTotals
            .Select(row => new BranchDueProgramDto(
                row.ProgramId,
                row.ProgramName,
                row.StudentCount,
                row.TotalPayable - (paidByProgram.GetValueOrDefault(row.ProgramId))))
            .OrderByDescending(row => row.TotalDue)
            .ThenBy(row => row.ProgramName)
            .ToList();

        var totalStudents = await enrollments
            .Select(e => e.StudentId)
            .Distinct()
            .CountAsync(cancellationToken);

        return new BranchDueReportDto(
            branch.Id,
            branch.Name,
            totalStudents,
            programRows.Sum(row => row.TotalDue),
            programRows);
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
