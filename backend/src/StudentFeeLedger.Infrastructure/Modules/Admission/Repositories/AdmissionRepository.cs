using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using StudentFeeLedger.Application.Modules.Admission.DTOs;
using StudentFeeLedger.Application.Modules.Admission.Interfaces;
using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Admission.Entities;
using StudentFeeLedger.Domain.Modules.Payments.Exceptions;
using StudentFeeLedger.Domain.Modules.Students.Entities;
using StudentFeeLedger.Infrastructure.Persistence;

namespace StudentFeeLedger.Infrastructure.Modules.Admission.Repositories;

public sealed class AdmissionRepository : IAdmissionRepository
{
    private const string AdmissionScope = "POST_STUDENT_ADMISSION";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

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

    public Task<AdmitStudentResponse> AddAdmissionAsync(
        Student student,
        Enrollment enrollment,
        IReadOnlyList<EnrollmentCourse> enrollmentCourses,
        AdmitStudentResponse response,
        string? idempotencyKey = null,
        string? requestHash = null,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.ExecuteInTransactionAsync(async ct =>
        {
            Guid? claimId = null;
            if (!string.IsNullOrWhiteSpace(idempotencyKey) && !string.IsNullOrWhiteSpace(requestHash))
            {
                claimId = Guid.NewGuid();
                var now = DateTimeOffset.UtcNow;
                var expiresAt = now.AddDays(7);

                var claimed = await _dbContext.Database.ExecuteSqlInterpolatedAsync(
                    $"""
                    INSERT INTO idempotency_records
                        ("Id", "IdempotencyKey", "Scope", "RequestHash", "ResponseStatusCode", "ResponseBody", "ExpiresAt", "CreatedAt")
                    VALUES
                        ({claimId.Value}, {idempotencyKey}, {AdmissionScope}, {requestHash}, {0}, {"{}"}, {expiresAt}, {now})
                    ON CONFLICT ("IdempotencyKey", "Scope") DO NOTHING
                    """,
                    ct);

                if (claimed == 0)
                {
                    var existing = await _dbContext.IdempotencyRecords
                        .FromSqlInterpolated(
                            $"SELECT * FROM idempotency_records WHERE \"IdempotencyKey\" = {idempotencyKey} AND \"Scope\" = {AdmissionScope} FOR UPDATE")
                        .AsNoTracking()
                        .FirstOrDefaultAsync(ct);

                    if (existing is not null)
                    {
                        if (!string.Equals(existing.RequestHash, requestHash, StringComparison.Ordinal))
                        {
                            throw new IdempotencyConflictException(idempotencyKey);
                        }

                        var cached = JsonSerializer.Deserialize<AdmitStudentResponse>(existing.ResponseBody, JsonOptions);
                        if (cached is not null && existing.ResponseStatusCode == 201)
                        {
                            return cached;
                        }
                    }
                }
            }

            _dbContext.Students.Add(student);
            _dbContext.Enrollments.Add(enrollment);
            _dbContext.EnrollmentCourses.AddRange(enrollmentCourses);
            await _dbContext.SaveChangesAsync(ct);

            if (claimId.HasValue)
            {
                var serialized = JsonSerializer.Serialize(response, JsonOptions);
                await _dbContext.Database.ExecuteSqlInterpolatedAsync(
                    $"""
                    UPDATE idempotency_records
                    SET "ResponseStatusCode" = {201}, "ResponseBody" = {serialized}
                    WHERE "Id" = {claimId.Value}
                    """,
                    ct);
            }

            return response;
        }, cancellationToken);
    }
}
