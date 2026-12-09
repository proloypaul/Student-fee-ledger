using StudentFeeLedger.Application.Modules.Admission.DTOs;
using StudentFeeLedger.Application.Modules.Admission.Interfaces;
using StudentFeeLedger.Application.Modules.Payments.Interfaces;
using StudentFeeLedger.Domain.Common;
using StudentFeeLedger.Domain.Modules.Admission.Entities;
using StudentFeeLedger.Domain.Modules.Students.Entities;

namespace StudentFeeLedger.Application.Modules.Admission.Services;

public sealed class AdmissionService : IAdmissionService
{
    private readonly IAdmissionRepository _repository;
    private readonly IFinancialCalculationService _financialCalculationService;

    public AdmissionService(
        IAdmissionRepository repository,
        IFinancialCalculationService financialCalculationService)
    {
        _repository = repository;
        _financialCalculationService = financialCalculationService;
    }

    public async Task<AdmitStudentResponse> AdmitStudentAsync(
        AdmitStudentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CourseIds is null || request.CourseIds.Count == 0)
        {
            throw new DomainException("At least one course must be selected.", "COURSES_REQUIRED");
        }

        if (request.CourseIds.Distinct().Count() != request.CourseIds.Count)
        {
            throw new DomainException("Duplicate course selections are not allowed.", "DUPLICATE_COURSE_SELECTION");
        }

        var branchExists = await _repository.BranchExistsAsync(request.BranchId, cancellationToken);
        if (!branchExists)
        {
            throw new KeyNotFoundException($"Branch '{request.BranchId}' was not found.");
        }

        var program = await _repository.GetProgramWithCoursesAsync(request.ProgramId, cancellationToken)
            ?? throw new KeyNotFoundException($"Program '{request.ProgramId}' was not found.");

        var programCoursesById = program.ProgramCourses
            .Select(pc => pc.Course)
            .ToDictionary(c => c.Id);

        var selectedCourses = new List<(Guid CourseId, string CourseName, long Fee)>(request.CourseIds.Count);
        foreach (var courseId in request.CourseIds)
        {
            if (!programCoursesById.TryGetValue(courseId, out var course))
            {
                throw new DomainException(
                    $"Course '{courseId}' does not belong to program '{program.Name}'.",
                    "INVALID_COURSE_FOR_PROGRAM");
            }
            selectedCourses.Add((course.Id, course.Name, course.Fee));
        }

        var feeResult = _financialCalculationService.CalculateAdmissionFees(
            selectedCourses.Select(c => c.Fee),
            request.DiscountPercent);

        var allocations = _financialCalculationService.AllocateCourseDiscounts(
            selectedCourses,
            feeResult.TotalFee,
            feeResult.DiscountAmount);

        var studentCode = $"STU-{DateTimeOffset.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var student = new Student(studentCode, request.Name, request.Mobile, request.Email);

        var enrollment = new Enrollment(
            student.Id,
            request.BranchId,
            request.ProgramId,
            feeResult.TotalFee,
            feeResult.DiscountPercent,
            feeResult.DiscountAmount,
            feeResult.TotalPayable);

        var enrollmentCourses = allocations
            .Select(a => new EnrollmentCourse(
                enrollment.Id,
                a.CourseId,
                a.CourseName,
                a.OriginalFee,
                a.AllocatedDiscount,
                a.FinalPayable))
            .ToList();

        var response = new AdmitStudentResponse(
            student.Id,
            student.StudentCode,
            student.FullName,
            student.Phone,
            enrollment.Id,
            enrollment.BranchId,
            enrollment.ProgramId,
            enrollment.TotalFee,
            enrollment.DiscountPercent,
            enrollment.DiscountAmount,
            enrollment.TotalPayable,
            enrollment.EnrolledAt,
            allocations.Select(a => new EnrollmentCourseBreakdownDto(
                a.CourseId,
                a.CourseName,
                a.OriginalFee,
                a.AllocatedDiscount,
                a.FinalPayable)).ToList());

        var requestHash = string.IsNullOrWhiteSpace(request.IdempotencyKey)
            ? null
            : Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(
                    $"{request.Name}|{request.Mobile}|{request.BranchId:N}|{request.ProgramId:N}|{request.DiscountPercent}|{string.Join(",", request.CourseIds.OrderBy(x => x))}")));

        return await _repository.AddAdmissionAsync(
            student,
            enrollment,
            enrollmentCourses,
            response,
            request.IdempotencyKey?.Trim(),
            requestHash,
            cancellationToken);
    }
}
