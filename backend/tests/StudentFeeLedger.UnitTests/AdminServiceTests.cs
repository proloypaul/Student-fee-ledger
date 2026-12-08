using StudentFeeLedger.Application.Common.Interfaces;
using StudentFeeLedger.Application.Modules.Admin.DTOs;
using StudentFeeLedger.Application.Modules.Admin.Interfaces;
using StudentFeeLedger.Application.Modules.Admin.Services;
using StudentFeeLedger.Domain.Common;
using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Admission.Entities;
using StudentFeeLedger.Domain.Modules.Payments.Entities;

namespace StudentFeeLedger.UnitTests;

public class AdminServiceTests
{
    private sealed class FakeCacheService : ICacheService
    {
        public Dictionary<string, object> Store { get; } = new();
        public int GetCalls { get; private set; }

        public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            GetCalls++;
            return Task.FromResult(Store.TryGetValue(key, out var val) ? (T?)val : default);
        }

        public Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
        {
            if (value is not null) Store[key] = value;
            return Task.CompletedTask;
        }

        public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            Store.Remove(key);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeAdminRepository : IAdminRepository
    {
        public List<Branch> Branches { get; } = new();
        public List<BranchReceiptCounter> Counters { get; } = new();
        public List<Program> Programs { get; } = new();
        public List<Course> Courses { get; } = new();
        public List<ProgramCourse> ProgramCourses { get; } = new();

        public Task<bool> BranchCodeExistsAsync(string code, CancellationToken cancellationToken = default)
            => Task.FromResult(Branches.Any(b => b.Code == code));

        public Task AddBranchWithCounterAsync(Branch branch, BranchReceiptCounter counter, CancellationToken cancellationToken = default)
        {
            Branches.Add(branch);
            Counters.Add(counter);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Branch>> GetBranchesAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<Branch>>(Branches);

        public Task AddProgramWithCoursesAsync(
            Program program,
            IReadOnlyList<Course> courses,
            IReadOnlyList<ProgramCourse> programCourses,
            CancellationToken cancellationToken = default)
        {
            Programs.Add(program);
            Courses.AddRange(courses);
            ProgramCourses.AddRange(programCourses);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Program>> GetProgramsWithCoursesAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<Program>>(Programs);

        public Task<IReadOnlyList<Course>> GetCoursesAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<Course>>(Courses);

        public Task<Course?> GetCourseByIdAsync(Guid courseId, CancellationToken cancellationToken = default)
            => Task.FromResult(Courses.FirstOrDefault(c => c.Id == courseId));

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }

    [Fact]
    public async Task CreateBranchAsync_CreatesBranchAndReceiptCounter()
    {
        var repo = new FakeAdminRepository();
        var sut = new AdminService(repo, new FakeCacheService());

        var result = await sut.CreateBranchAsync(new CreateBranchRequest("01", "Dhaka Main", "Dhanmondi"));

        Assert.Equal("01", result.Code);
        Assert.Equal("Dhaka Main", result.Name);
        Assert.Single(repo.Branches);
        Assert.Single(repo.Counters);
        Assert.Equal(0L, repo.Counters[0].LastSequence);
    }

    [Fact]
    public async Task CreateBranchAsync_DuplicateCode_ThrowsDomainException()
    {
        var repo = new FakeAdminRepository();
        var sut = new AdminService(repo, new FakeCacheService());
        await sut.CreateBranchAsync(new CreateBranchRequest("01", "Dhaka Main"));

        await Assert.ThrowsAsync<DomainException>(() =>
            sut.CreateBranchAsync(new CreateBranchRequest("01", "Dhaka North")));
    }

    [Fact]
    public async Task CreateProgramAsync_WithMultipleCourses_Succeeds()
    {
        var repo = new FakeAdminRepository();
        var sut = new AdminService(repo, new FakeCacheService());

        var request = new CreateProgramRequest(
            "Web Development - Spring 2027",
            "Full-stack",
            null,
            null,
            [
                new CreateProgramCourseRequest("Frontend Development", 15000),
                new CreateProgramCourseRequest("Backend Development", 20000),
                new CreateProgramCourseRequest("Database", 10000)
            ]);

        var result = await sut.CreateProgramAsync(request);

        Assert.Equal("Web Development - Spring 2027", result.Name);
        Assert.Equal(3, result.Courses.Count);
        Assert.Single(repo.Programs);
        Assert.Equal(3, repo.Courses.Count);
    }

    [Fact]
    public async Task CreateProgramAsync_NegativeCourseFee_ThrowsDomainException()
    {
        var repo = new FakeAdminRepository();
        var sut = new AdminService(repo, new FakeCacheService());

        var request = new CreateProgramRequest(
            "Invalid Program",
            null,
            null,
            null,
            [new CreateProgramCourseRequest("Course A", -500)]);

        await Assert.ThrowsAsync<DomainException>(() => sut.CreateProgramAsync(request));
    }

    [Fact]
    public async Task UpdateCourseFeeAsync_UpdatesCourseFee_WithoutChangingEnrollmentSnapshot()
    {
        var repo = new FakeAdminRepository();
        var course = new Course("Backend Development", 20000);
        repo.Courses.Add(course);

        var snapshot = new EnrollmentCourse(
            Guid.NewGuid(),
            course.Id,
            course.Name,
            course.Fee,
            2000,
            18000);

        var sut = new AdminService(repo, new FakeCacheService());
        var updated = await sut.UpdateCourseFeeAsync(course.Id, new UpdateCourseFeeRequest(25000));

        Assert.Equal(25000L, updated.Fee);
        Assert.Equal(20000L, snapshot.OriginalCourseFee);
        Assert.Equal(18000L, snapshot.FinalPayableAmount);
    }

    [Fact]
    public async Task GetBranchesAsync_CachesOnMiss_ReturnsOnHit_AndInvalidatesOnCreate()
    {
        var repo = new FakeAdminRepository();
        var cache = new FakeCacheService();
        var sut = new AdminService(repo, cache);

        await sut.CreateBranchAsync(new CreateBranchRequest("01", "Dhaka Main"));

        // First call: cache miss -> populates cache
        var first = await sut.GetBranchesAsync();
        Assert.Single(first);
        Assert.True(cache.Store.ContainsKey("branches:all"));

        // Second call: cache hit
        var second = await sut.GetBranchesAsync();
        Assert.Single(second);
        Assert.Equal(2, cache.GetCalls);

        // Create another branch -> invalidates cache
        await sut.CreateBranchAsync(new CreateBranchRequest("02", "Chittagong"));
        Assert.False(cache.Store.ContainsKey("branches:all"));
    }
}
