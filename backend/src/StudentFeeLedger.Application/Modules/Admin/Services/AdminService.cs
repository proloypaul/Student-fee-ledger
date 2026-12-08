using StudentFeeLedger.Application.Common.Interfaces;
using StudentFeeLedger.Application.Modules.Admin.DTOs;
using StudentFeeLedger.Application.Modules.Admin.Interfaces;
using StudentFeeLedger.Application.Modules.Admin.Mappers;
using StudentFeeLedger.Domain.Common;
using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Payments.Entities;

namespace StudentFeeLedger.Application.Modules.Admin.Services;

public sealed class AdminService : IAdminService
{
    private const string BranchesCacheKey = "branches:all";
    private const string ProgramsCacheKey = "programs:all";
    private const string CoursesCacheKey = "courses:all";

    private readonly IAdminRepository _repository;
    private readonly ICacheService _cacheService;
    private readonly TimeSpan _cacheTtl;

    public AdminService(
        IAdminRepository repository,
        ICacheService cacheService,
        CacheOptions? cacheOptions = null)
    {
        _repository = repository;
        _cacheService = cacheService;
        _cacheTtl = cacheOptions?.DefaultTtl ?? TimeSpan.FromMinutes(10);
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
        await _cacheService.RemoveAsync(BranchesCacheKey, cancellationToken);

        return branch.ToDto();
    }

    public async Task<IReadOnlyList<BranchDto>> GetBranchesAsync(CancellationToken cancellationToken = default)
    {
        var cached = await _cacheService.GetAsync<IReadOnlyList<BranchDto>>(BranchesCacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var branches = await _repository.GetBranchesAsync(cancellationToken);
        var dtos = branches.Select(b => b.ToDto()).ToList();
        await _cacheService.SetAsync(BranchesCacheKey, (IReadOnlyList<BranchDto>)dtos, _cacheTtl, cancellationToken);
        return dtos;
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
        await _cacheService.RemoveAsync(ProgramsCacheKey, cancellationToken);
        await _cacheService.RemoveAsync(CoursesCacheKey, cancellationToken);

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
        var cached = await _cacheService.GetAsync<IReadOnlyList<ProgramDto>>(ProgramsCacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var programs = await _repository.GetProgramsWithCoursesAsync(cancellationToken);
        var dtos = programs.Select(p => p.ToDto()).ToList();
        await _cacheService.SetAsync(ProgramsCacheKey, (IReadOnlyList<ProgramDto>)dtos, _cacheTtl, cancellationToken);
        return dtos;
    }

    public async Task<IReadOnlyList<CourseDto>> GetCoursesAsync(CancellationToken cancellationToken = default)
    {
        var cached = await _cacheService.GetAsync<IReadOnlyList<CourseDto>>(CoursesCacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var courses = await _repository.GetCoursesAsync(cancellationToken);
        var dtos = courses.Select(c => c.ToDto()).ToList();
        await _cacheService.SetAsync(CoursesCacheKey, (IReadOnlyList<CourseDto>)dtos, _cacheTtl, cancellationToken);
        return dtos;
    }

    public async Task<CourseDto> UpdateCourseFeeAsync(Guid courseId, UpdateCourseFeeRequest request, CancellationToken cancellationToken = default)
    {
        var course = await _repository.GetCourseByIdAsync(courseId, cancellationToken)
            ?? throw new KeyNotFoundException($"Course '{courseId}' was not found.");

        course.UpdateFee(request.Fee);
        await _repository.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveAsync(CoursesCacheKey, cancellationToken);
        await _cacheService.RemoveAsync($"courses:{courseId}", cancellationToken);
        await _cacheService.RemoveAsync(ProgramsCacheKey, cancellationToken);

        return course.ToDto();
    }
}
