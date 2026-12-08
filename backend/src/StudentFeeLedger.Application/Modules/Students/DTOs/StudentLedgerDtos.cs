namespace StudentFeeLedger.Application.Modules.Students.DTOs;

public sealed record StudentListQuery(
    string? Search = null,
    int Page = 1,
    int PageSize = 10,
    string SortBy = "createdAt",
    string SortDir = "desc");

public sealed record StudentListItemDto(
    Guid StudentId,
    string StudentCode,
    string Name,
    string Mobile,
    string ProgramName,
    long TotalPayable,
    long TotalPaid,
    long TotalDue);

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

public sealed record FinancialSummaryDto(
    long TotalFee,
    decimal DiscountPercent,
    long Discount,
    long TotalPayable,
    long TotalPaid,
    long TotalDue);

public sealed record StudentCourseLedgerDto(
    Guid CourseId,
    string CourseName,
    long OriginalFee,
    long DiscountAmount,
    long PayableAmount);

public sealed record StudentPaymentHistoryDto(
    Guid PaymentId,
    string ReceiptNumber,
    long Amount,
    string PaymentMethod,
    DateTimeOffset PaidAt,
    bool IsReversed,
    string? Notes);

public sealed record StudentReversalHistoryDto(
    Guid ReversalId,
    Guid PaymentId,
    string ReceiptNumber,
    long Amount,
    string Reason,
    DateTimeOffset ReversedAt,
    string? ReversedBy);

public sealed record StudentDetailsDto(
    Guid StudentId,
    string StudentCode,
    string Name,
    string Mobile,
    string? Email,
    string BranchName,
    string BranchCode,
    string ProgramName,
    DateTimeOffset EnrolledAt,
    FinancialSummaryDto FinancialSummary,
    IReadOnlyList<StudentCourseLedgerDto> Courses,
    IReadOnlyList<StudentPaymentHistoryDto> Payments,
    IReadOnlyList<StudentReversalHistoryDto> Reversals);
