using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Payments.Entities;

namespace StudentFeeLedger.Application.Modules.Admin.Interfaces;

public interface IAdminRepository
{
    Task<bool> BranchCodeExistsAsync(string code, CancellationToken cancellationToken = default);
    Task AddBranchWithCounterAsync(Branch branch, BranchReceiptCounter counter, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Branch>> GetBranchesAsync(CancellationToken cancellationToken = default);

    Task AddProgramWithCoursesAsync(
        Program program,
        IReadOnlyList<Course> courses,
        IReadOnlyList<ProgramCourse> programCourses,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Program>> GetProgramsWithCoursesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Course>> GetCoursesAsync(CancellationToken cancellationToken = default);
    Task<Course?> GetCourseByIdAsync(Guid courseId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
