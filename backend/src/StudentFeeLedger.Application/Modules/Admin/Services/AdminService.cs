using StudentFeeLedger.Application.Modules.Admin.DTOs;
using StudentFeeLedger.Application.Modules.Admin.Interfaces;
using StudentFeeLedger.Application.Modules.Admin.Mappers;
using StudentFeeLedger.Domain.Common;
using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Payments.Entities;

namespace StudentFeeLedger.Application.Modules.Admin.Services;

public sealed class AdminService : IAdminService
{
    private readonly IAdminRepository _repository;

    public AdminService(IAdminRepository repository)
    {
        _repository = repository;
    }

    public async Task<BranchDto> CreateBranchAsync(CreateBranchRequest request, CancellationToken cancellationToken = default)
    {
        var branch = new Branch(request.Code, request.Name, request.Address);

        if (await _repository.BranchCodeExistsAsync(branch.Code, cancellationToken))
        {
            throw new DomainException($"Branch code '{branch.Code}' already exists.", "DUPLICATE_BRANCH_CODE");
        }

        var counter = new BranchReceiptCounter(branch.Id, 0);
        await _repository.AddBranchWithCounterAsync(branch, counter, cancellationToken);

        return branch.ToDto();
    }

    public async Task<IReadOnlyList<BranchDto>> GetBranchesAsync(CancellationToken cancellationToken = default)
    {
        var branches = await _repository.GetBranchesAsync(cancellationToken);
        return branches.Select(b => b.ToDto()).ToList();
    }

    public async Task<ProgramDto> CreateProgramAsync(CreateProgramRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Courses is null || request.Courses.Count == 0)
        {
            throw new DomainException("At least one course is required to create a program.", "PROGRAM_COURSES_REQUIRED");
        }

        var program = new Program(request.Name, request.Description, request.StartDate, request.EndDate);
        var courses = new List<Course>(request.Courses.Count);
        var programCourses = new List<ProgramCourse>(request.Courses.Count);

        foreach (var courseReq in request.Courses)
        {
            var course = new Course(courseReq.Name, courseReq.Fee, courseReq.Code);
            courses.Add(course);
            programCourses.Add(new ProgramCourse(program.Id, course.Id));
        }

        await _repository.AddProgramWithCoursesAsync(program, courses, programCourses, cancellationToken);

        return new ProgramDto(
            program.Id,
            program.Name,
            program.Description,
            program.StartDate,
            program.EndDate,
            program.IsActive,
            program.CreatedAt,
            courses.Select(c => c.ToDto()).ToList());
    }

    public async Task<IReadOnlyList<ProgramDto>> GetProgramsAsync(CancellationToken cancellationToken = default)
    {
        var programs = await _repository.GetProgramsWithCoursesAsync(cancellationToken);
        return programs.Select(p => p.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<CourseDto>> GetCoursesAsync(CancellationToken cancellationToken = default)
    {
        var courses = await _repository.GetCoursesAsync(cancellationToken);
        return courses.Select(c => c.ToDto()).ToList();
    }

    public async Task<CourseDto> UpdateCourseFeeAsync(Guid courseId, UpdateCourseFeeRequest request, CancellationToken cancellationToken = default)
    {
        var course = await _repository.GetCourseByIdAsync(courseId, cancellationToken)
            ?? throw new KeyNotFoundException($"Course '{courseId}' was not found.");

        course.UpdateFee(request.Fee);
        await _repository.SaveChangesAsync(cancellationToken);

        return course.ToDto();
    }
}
