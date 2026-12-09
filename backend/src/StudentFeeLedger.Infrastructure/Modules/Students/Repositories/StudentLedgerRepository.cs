using Microsoft.EntityFrameworkCore;
using StudentFeeLedger.Application.Modules.Students.DTOs;
using StudentFeeLedger.Application.Modules.Students.Interfaces;
using StudentFeeLedger.Application.Modules.Students.Specifications;
using StudentFeeLedger.Infrastructure.Persistence;

namespace StudentFeeLedger.Infrastructure.Modules.Students.Repositories;

public sealed class StudentLedgerRepository : IStudentLedgerRepository
{
    private readonly ApplicationDbContext _dbContext;

    public StudentLedgerRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<StudentListItemDto>> GetStudentsAsync(
        StudentListQuery query,
        CancellationToken cancellationToken = default)
    {
        var term = query.Search?.Trim();
        var baseQuery = _dbContext.Students
            .AsNoTracking()
            .Where(s => s.Enrollments.Any());

        if (!string.IsNullOrWhiteSpace(term))
        {
            var pattern = $"%{term}%";
            baseQuery = baseQuery.Where(s =>
                EF.Functions.ILike(s.FullName, pattern) ||
                EF.Functions.ILike(s.Phone, pattern) ||
                EF.Functions.ILike(s.StudentCode, pattern));
        }

        var totalCount = await baseQuery.CountAsync(cancellationToken);

        var desc = string.Equals(query.SortDir, "desc", StringComparison.OrdinalIgnoreCase);
        var ordered = (query.SortBy?.ToLowerInvariant()) switch
        {
            "totalpayable" => desc
                ? baseQuery.OrderByDescending(s => s.Enrollments.OrderByDescending(e => e.EnrolledAt).First().TotalPayable)
                : baseQuery.OrderBy(s => s.Enrollments.OrderByDescending(e => e.EnrolledAt).First().TotalPayable),
            "totaldue" => desc
                ? baseQuery.OrderByDescending(s =>
                    s.Enrollments.OrderByDescending(e => e.EnrolledAt).First().TotalPayable -
                    (s.Enrollments.OrderByDescending(e => e.EnrolledAt).First().Payments.Where(p => p.Reversal == null).Sum(p => (long?)p.Amount) ?? 0L))
                : baseQuery.OrderBy(s =>
                    s.Enrollments.OrderByDescending(e => e.EnrolledAt).First().TotalPayable -
                    (s.Enrollments.OrderByDescending(e => e.EnrolledAt).First().Payments.Where(p => p.Reversal == null).Sum(p => (long?)p.Amount) ?? 0L)),
            "name" => desc
                ? baseQuery.OrderByDescending(s => s.FullName)
                : baseQuery.OrderBy(s => s.FullName),
            _ => desc
                ? baseQuery.OrderByDescending(s => s.CreatedAt)
                : baseQuery.OrderBy(s => s.CreatedAt)
        };

        var items = await ordered
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(s => new StudentListItemDto(
                s.Id,
                s.StudentCode,
                s.FullName,
                s.Phone,
                s.Enrollments.OrderByDescending(e => e.EnrolledAt).First().Program.Name,
                s.Enrollments.OrderByDescending(e => e.EnrolledAt).First().TotalPayable,
                s.Enrollments.OrderByDescending(e => e.EnrolledAt).First().Payments.Where(p => p.Reversal == null).Sum(p => (long?)p.Amount) ?? 0L,
                s.Enrollments.OrderByDescending(e => e.EnrolledAt).First().TotalPayable -
                (s.Enrollments.OrderByDescending(e => e.EnrolledAt).First().Payments.Where(p => p.Reversal == null).Sum(p => (long?)p.Amount) ?? 0L)))
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);
        return new PagedResult<StudentListItemDto>(items, query.Page, query.PageSize, totalCount, totalPages);
    }

    public async Task<StudentDetailsDto?> GetStudentDetailsAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        var student = await _dbContext.Students
            .AsNoTracking()
            .AsSplitQuery()
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Branch)
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Program)
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.EnrollmentCourses)
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Payments)
                    .ThenInclude(p => p.Reversal)
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);

        var enrollment = student?.Enrollments.OrderByDescending(e => e.EnrolledAt).FirstOrDefault();
        if (student is null || enrollment is null)
        {
            return null;
        }
        var validPaid = enrollment.Payments
            .Where(p => p.Reversal is null)
            .Sum(p => p.Amount);

        var summary = new FinancialSummaryDto(
            enrollment.TotalFee,
            enrollment.DiscountPercent,
            enrollment.DiscountAmount,
            enrollment.TotalPayable,
            validPaid,
            enrollment.TotalPayable - validPaid);

        var courses = enrollment.EnrollmentCourses
            .Select(ec => new StudentCourseLedgerDto(
                ec.CourseId,
                ec.CourseNameSnapshot,
                ec.OriginalCourseFee,
                ec.AllocatedDiscountAmount,
                ec.FinalPayableAmount))
            .ToList();

        var payments = enrollment.Payments
            .OrderByDescending(p => p.PaidAt)
            .Select(p => new StudentPaymentHistoryDto(
                p.Id,
                p.ReceiptNumber,
                p.Amount,
                p.PaymentMethod,
                p.PaidAt,
                p.Reversal is not null,
                p.Notes))
            .ToList();

        var reversals = enrollment.Payments
            .Where(p => p.Reversal is not null)
            .OrderByDescending(p => p.Reversal!.ReversedAt)
            .Select(p => new StudentReversalHistoryDto(
                p.Reversal!.Id,
                p.Id,
                p.ReceiptNumber,
                p.Amount,
                p.Reversal.Reason,
                p.Reversal.ReversedAt,
                p.Reversal.ReversedBy))
            .ToList();

        return new StudentDetailsDto(
            student.Id,
            student.StudentCode,
            student.FullName,
            student.Phone,
            student.Email,
            enrollment.Branch.Name,
            enrollment.Branch.Code,
            enrollment.Program.Name,
            enrollment.EnrolledAt,
            summary,
            courses,
            payments,
            reversals);
    }
}
