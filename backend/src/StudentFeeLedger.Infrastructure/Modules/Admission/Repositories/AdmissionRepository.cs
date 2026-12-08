using Microsoft.EntityFrameworkCore;
using StudentFeeLedger.Application.Modules.Admission.Interfaces;
using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Admission.Entities;
using StudentFeeLedger.Domain.Modules.Students.Entities;
using StudentFeeLedger.Infrastructure.Persistence;

namespace StudentFeeLedger.Infrastructure.Modules.Admission.Repositories;

public sealed class AdmissionRepository : IAdmissionRepository
{
    private readonly ApplicationDbContext _dbContext;

    public AdmissionRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> BranchExistsAsync(Guid branchId, CancellationToken cancellationToken = default)
        => _dbContext.Branches.AnyAsync(b => b.Id == branchId, cancellationToken);

    public Task<Program?> GetProgramWithCoursesAsync(Guid programId, CancellationToken cancellationToken = default)
        => _dbContext.Programs
            .AsNoTracking()
            .Include(p => p.ProgramCourses)
                .ThenInclude(pc => pc.Course)
            .FirstOrDefaultAsync(p => p.Id == programId, cancellationToken);

    public async Task AddAdmissionAsync(
        Student student,
        Enrollment enrollment,
        IReadOnlyList<EnrollmentCourse> enrollmentCourses,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        _dbContext.Students.Add(student);
        _dbContext.Enrollments.Add(enrollment);
        _dbContext.EnrollmentCourses.AddRange(enrollmentCourses);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
