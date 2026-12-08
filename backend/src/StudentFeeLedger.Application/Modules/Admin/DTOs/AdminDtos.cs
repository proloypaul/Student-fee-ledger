using System.ComponentModel.DataAnnotations;

namespace StudentFeeLedger.Application.Modules.Admin.DTOs;

public sealed record CreateBranchRequest(
    [Required, RegularExpression(@"^\d{2}$", ErrorMessage = "Branch code must be exactly 2 digits.")] string Code,
    [Required, StringLength(150, MinimumLength = 2)] string Name,
    [StringLength(300)] string? Address = null);

public sealed record BranchDto(
    Guid BranchId,
    string Code,
    string Name,
    string? Address,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record CreateProgramCourseRequest(string Name, long Fee, string? Code = null);

public sealed record CreateProgramRequest(
    string Name,
    string? Description,
    DateTimeOffset? StartDate,
    DateTimeOffset? EndDate,
    IReadOnlyList<CreateProgramCourseRequest> Courses);

public sealed record CourseDto(
    Guid CourseId,
    string Code,
    string Name,
    long Fee,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record ProgramDto(
    Guid ProgramId,
    string Name,
    string? Description,
    DateTimeOffset StartDate,
    DateTimeOffset? EndDate,
    bool IsActive,
    DateTimeOffset CreatedAt,
    IReadOnlyList<CourseDto> Courses);

public sealed record UpdateCourseFeeRequest(long Fee);
