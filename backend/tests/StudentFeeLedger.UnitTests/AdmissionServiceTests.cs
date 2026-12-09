using StudentFeeLedger.Application.Modules.Admission.DTOs;
using StudentFeeLedger.Application.Modules.Admission.Interfaces;
using StudentFeeLedger.Application.Modules.Admission.Services;
using StudentFeeLedger.Application.Modules.Payments.Services;
using StudentFeeLedger.Domain.Common;
using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Admission.Entities;
using StudentFeeLedger.Domain.Modules.Students.Entities;

namespace StudentFeeLedger.UnitTests;

public class AdmissionServiceTests
{
    private sealed class FakeAdmissionRepository : IAdmissionRepository
    {
        public HashSet<Guid> ValidBranches { get; } = new();
        public Dictionary<Guid, Program> Programs { get; } = new();
        public List<Student> Students { get; } = new();
        public List<Enrollment> Enrollments { get; } = new();
        public List<EnrollmentCourse> EnrollmentCourses { get; } = new();

        public Task<bool> BranchExistsAsync(Guid branchId, CancellationToken cancellationToken = default)
            => Task.FromResult(ValidBranches.Contains(branchId));

        public Task<Program?> GetProgramWithCoursesAsync(Guid programId, CancellationToken cancellationToken = default)
            => Task.FromResult(Programs.TryGetValue(programId, out var p) ? p : null);

        public Task<AdmitStudentResponse> AddAdmissionAsync(
            Student student,
            Enrollment enrollment,
            IReadOnlyList<EnrollmentCourse> enrollmentCourses,
            AdmitStudentResponse response,
            string? idempotencyKey = null,
            string? requestHash = null,
            CancellationToken cancellationToken = default)
        {
            Students.Add(student);
            Enrollments.Add(enrollment);
            EnrollmentCourses.AddRange(enrollmentCourses);
            return Task.FromResult(response);
        }
    }

    private static (AdmissionService Sut, FakeAdmissionRepository Repo, Guid BranchId, Program Program, List<Course> Courses) CreateSetup()
    {
        var repo = new FakeAdmissionRepository();
        var branchId = Guid.NewGuid();
        repo.ValidBranches.Add(branchId);

        var program = new Program("Web Development - Spring 2027");
        var c1 = new Course("Frontend", 15000);
        var c2 = new Course("Backend", 20000);
        var c3 = new Course("Database", 10000);
        program.ProgramCourses.Add(new ProgramCourse(program.Id, c1.Id) { });

        // Attach navigation properties via reflection-free helper: use ProgramCourse internal/public or test-friendly setup
        typeof(ProgramCourse).GetProperty(nameof(ProgramCourse.Course))!.SetValue(program.ProgramCourses.ElementAt(0), c1);
        var pc2 = new ProgramCourse(program.Id, c2.Id);
        typeof(ProgramCourse).GetProperty(nameof(ProgramCourse.Course))!.SetValue(pc2, c2);
        var pc3 = new ProgramCourse(program.Id, c3.Id);
        typeof(ProgramCourse).GetProperty(nameof(ProgramCourse.Course))!.SetValue(pc3, c3);
        program.ProgramCourses.Add(pc2);
        program.ProgramCourses.Add(pc3);

        repo.Programs[program.Id] = program;
        var sut = new AdmissionService(repo, new FinancialCalculationService());
        return (sut, repo, branchId, program, [c1, c2, c3]);
    }

    [Fact]
    public async Task AdmitStudentAsync_SuccessfulAdmission_CalculatesCourseBreakdown()
    {
        var (sut, repo, branchId, program, courses) = CreateSetup();

        var result = await sut.AdmitStudentAsync(new AdmitStudentRequest(
            "Rahim Ahmed",
            "01711111111",
            program.Id,
            branchId,
            courses.Select(c => c.Id).ToList(),
            15.00m));

        Assert.Equal(45000L, result.TotalFee);
        Assert.Equal(6750L, result.DiscountAmount);
        Assert.Equal(38250L, result.TotalPayable);
        Assert.Equal(3, result.Courses.Count);
        Assert.Equal(6750L, result.Courses.Sum(c => c.DiscountAmount));
        Assert.Single(repo.Students);
        Assert.Single(repo.Enrollments);
        Assert.Equal(3, repo.EnrollmentCourses.Count);
    }

    [Fact]
    public async Task AdmitStudentAsync_InvalidProgram_ThrowsKeyNotFoundException()
    {
        var (sut, repo, branchId, _, courses) = CreateSetup();

        await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.AdmitStudentAsync(new AdmitStudentRequest(
            "Rahim", "01711111111", Guid.NewGuid(), branchId, [courses[0].Id], 0m)));

        Assert.Empty(repo.Students);
    }

    [Fact]
    public async Task AdmitStudentAsync_CourseNotInProgram_ThrowsDomainException()
    {
        var (sut, repo, branchId, program, _) = CreateSetup();

        await Assert.ThrowsAsync<DomainException>(() => sut.AdmitStudentAsync(new AdmitStudentRequest(
            "Rahim", "01711111111", program.Id, branchId, [Guid.NewGuid()], 0m)));

        Assert.Empty(repo.Students);
    }

    [Fact]
    public async Task AdmitStudentAsync_DuplicateCourses_ThrowsDomainException()
    {
        var (sut, repo, branchId, program, courses) = CreateSetup();

        await Assert.ThrowsAsync<DomainException>(() => sut.AdmitStudentAsync(new AdmitStudentRequest(
            "Rahim", "01711111111", program.Id, branchId, [courses[0].Id, courses[0].Id], 0m)));

        Assert.Empty(repo.Students);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    [InlineData(10.123)]
    public async Task AdmitStudentAsync_InvalidDiscount_ThrowsDomainException(decimal discount)
    {
        var (sut, repo, branchId, program, courses) = CreateSetup();

        await Assert.ThrowsAsync<DomainException>(() => sut.AdmitStudentAsync(new AdmitStudentRequest(
            "Rahim", "01711111111", program.Id, branchId, [courses[0].Id], discount)));

        Assert.Empty(repo.Students);
    }
}
