using StudentFeeLedger.Application.Modules.Admin.DTOs;

namespace StudentFeeLedger.Application.Modules.Admin.Interfaces;

public interface IAdminService
{
    Task<BranchDto> CreateBranchAsync(CreateBranchRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BranchDto>> GetBranchesAsync(CancellationToken cancellationToken = default);

    Task<ProgramDto> CreateProgramAsync(CreateProgramRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProgramDto>> GetProgramsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CourseDto>> GetCoursesAsync(CancellationToken cancellationToken = default);
    Task<CourseDto> UpdateCourseFeeAsync(Guid courseId, UpdateCourseFeeRequest request, CancellationToken cancellationToken = default);
}
