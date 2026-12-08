using StudentFeeLedger.Application.Modules.Admin.DTOs;
using StudentFeeLedger.Domain.Modules.Admin.Entities;

namespace StudentFeeLedger.Application.Modules.Admin.Mappers;

public static class AdminMapper
{
    public static BranchDto ToDto(this Branch branch) => new(
        branch.Id,
        branch.Code,
        branch.Name,
        branch.Address,
        branch.IsActive,
        branch.CreatedAt,
        branch.UpdatedAt);

    public static CourseDto ToDto(this Course course) => new(
        course.Id,
        course.Code,
        course.Name,
        course.Fee,
        course.IsActive,
        course.CreatedAt,
        course.UpdatedAt);

    public static ProgramDto ToDto(this Program program) => new(
        program.Id,
        program.Name,
        program.Description,
        program.StartDate,
        program.EndDate,
        program.IsActive,
        program.CreatedAt,
        program.ProgramCourses.Select(pc => pc.Course.ToDto()).ToList());
}
