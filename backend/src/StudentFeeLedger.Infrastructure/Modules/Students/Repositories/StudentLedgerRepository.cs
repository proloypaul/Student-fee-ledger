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
        var spec = new StudentListSpecification(query);

        var filtered = _dbContext.Students
            .AsNoTracking()
            .Where(spec.Criteria);

        var totalCount = await filtered.CountAsync(cancellationToken);

        var ordered = spec.SortBy switch
        {
            "totalpayable" => spec.SortDescending
                ? filtered.OrderByDescending(s => s.Enrollment!.TotalPayable)
                : filtered.OrderBy(s => s.Enrollment!.TotalPayable),
            "totaldue" => spec.SortDescending
                ? filtered.OrderByDescending(s =>
                    s.Enrollment!.TotalPayable -
                    (s.Enrollment.Payments.Where(p => p.Reversal == null).Sum(p => (long?)p.Amount) ?? 0L))
                : filtered.OrderBy(s =>
                    s.Enrollment!.TotalPayable -
                    (s.Enrollment.Payments.Where(p => p.Reversal == null).Sum(p => (long?)p.Amount) ?? 0L)),
            "name" => spec.SortDescending
                ? filtered.OrderByDescending(s => s.FullName)
                : filtered.OrderBy(s => s.FullName),
            _ => spec.SortDescending
                ? filtered.OrderByDescending(s => s.CreatedAt)
                : filtered.OrderBy(s => s.CreatedAt)
        };

        var items = await ordered
            .Skip(spec.Skip)
            .Take(spec.Take)
            .Select(s => new StudentListItemDto(
                s.Id,
                s.StudentCode,
                s.FullName,
                s.Phone,
                s.Enrollment!.Program.Name,
                s.Enrollment.TotalPayable,
                s.Enrollment.Payments.Where(p => p.Reversal == null).Sum(p => (long?)p.Amount) ?? 0L,
                s.Enrollment.TotalPayable - (s.Enrollment.Payments.Where(p => p.Reversal == null).Sum(p => (long?)p.Amount) ?? 0L)))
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
            .Include(s => s.Enrollment!)
                .ThenInclude(e => e.Branch)
            .Include(s => s.Enrollment!)
                .ThenInclude(e => e.Program)
            .Include(s => s.Enrollment!)
                .ThenInclude(e => e.EnrollmentCourses)
            .Include(s => s.Enrollment!)
                .ThenInclude(e => e.Payments)
                    .ThenInclude(p => p.Reversal)
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);

        if (student?.Enrollment is null)
        {
            return null;
        }

        var enrollment = student.Enrollment;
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
