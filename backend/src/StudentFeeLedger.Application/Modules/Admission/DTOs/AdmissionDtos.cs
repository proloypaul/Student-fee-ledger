namespace StudentFeeLedger.Application.Modules.Admission.DTOs;

public sealed record AdmitStudentRequest(
    string Name,
    string Mobile,
    Guid ProgramId,
    Guid BranchId,
    IReadOnlyList<Guid> CourseIds,
    decimal DiscountPercent,
    string? Email = null);

public sealed record EnrollmentCourseBreakdownDto(
    Guid CourseId,
    string CourseName,
    long OriginalFee,
    long DiscountAmount,
    long PayableAmount);

public sealed record AdmitStudentResponse(
    Guid StudentId,
    string StudentCode,
    string Name,
    string Mobile,
    Guid EnrollmentId,
    Guid BranchId,
    Guid ProgramId,
    long TotalFee,
    decimal DiscountPercent,
    long DiscountAmount,
    long TotalPayable,
    DateTimeOffset EnrolledAt,
    IReadOnlyList<EnrollmentCourseBreakdownDto> Courses);
