using Microsoft.EntityFrameworkCore;
using StudentFeeLedger.Application.Modules.Admin.Interfaces;
using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Payments.Entities;
using StudentFeeLedger.Infrastructure.Persistence;

namespace StudentFeeLedger.Infrastructure.Modules.Admin.Repositories;

public sealed class AdminRepository : IAdminRepository
{
    private readonly ApplicationDbContext _dbContext;

    public AdminRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> BranchCodeExistsAsync(string code, CancellationToken cancellationToken = default)
        => _dbContext.Branches.AnyAsync(b => b.Code == code, cancellationToken);

    public async Task AddBranchWithCounterAsync(
        Branch branch,
        BranchReceiptCounter counter,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        _dbContext.Branches.Add(branch);
        _dbContext.BranchReceiptCounters.Add(counter);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Branch>> GetBranchesAsync(CancellationToken cancellationToken = default)
        => await _dbContext.Branches
            .AsNoTracking()
            .OrderBy(b => b.Code)
            .ToListAsync(cancellationToken);

    public async Task AddProgramWithCoursesAsync(
        Program program,
        IReadOnlyList<Course> courses,
        IReadOnlyList<ProgramCourse> programCourses,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        _dbContext.Programs.Add(program);
        _dbContext.Courses.AddRange(courses);
        _dbContext.ProgramCourses.AddRange(programCourses);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Program>> GetProgramsWithCoursesAsync(CancellationToken cancellationToken = default)
        => await _dbContext.Programs
            .AsNoTracking()
            .Include(p => p.ProgramCourses)
                .ThenInclude(pc => pc.Course)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Course>> GetCoursesAsync(CancellationToken cancellationToken = default)
        => await _dbContext.Courses
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

    public Task<Course?> GetCourseByIdAsync(Guid courseId, CancellationToken cancellationToken = default)
        => _dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _dbContext.SaveChangesAsync(cancellationToken);
}
