using StudentFeeLedger.Application.Modules.Admission.DTOs;
using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Admission.Entities;
using StudentFeeLedger.Domain.Modules.Students.Entities;

namespace StudentFeeLedger.Application.Modules.Admission.Interfaces;

public interface IAdmissionRepository
{
    Task<bool> BranchExistsAsync(Guid branchId, CancellationToken cancellationToken = default);
    Task<Program?> GetProgramWithCoursesAsync(Guid programId, CancellationToken cancellationToken = default);
    Task<AdmitStudentResponse> AddAdmissionAsync(
        Student student,
        Enrollment enrollment,
        IReadOnlyList<EnrollmentCourse> enrollmentCourses,
        AdmitStudentResponse response,
        string? idempotencyKey = null,
        string? requestHash = null,
        CancellationToken cancellationToken = default);
}
