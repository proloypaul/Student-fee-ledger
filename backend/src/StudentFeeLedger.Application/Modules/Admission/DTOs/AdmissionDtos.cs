using System.ComponentModel.DataAnnotations;

namespace StudentFeeLedger.Application.Modules.Admission.DTOs;

public sealed record AdmitStudentRequest(
    [Required, StringLength(150, MinimumLength = 2)] string Name,
    [Required, StringLength(30, MinimumLength = 6)] string Mobile,
    [Required] Guid ProgramId,
    [Required] Guid BranchId,
    [Required, MinLength(1)] IReadOnlyList<Guid> CourseIds,
    [Range(0, 100)] decimal DiscountPercent,
    [EmailAddress, StringLength(150)] string? Email = null,
    [StringLength(100)] string? IdempotencyKey = null);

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
