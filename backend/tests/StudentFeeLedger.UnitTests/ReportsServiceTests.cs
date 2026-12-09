using StudentFeeLedger.Application.Modules.Reports.DTOs;
using StudentFeeLedger.Application.Modules.Reports.Interfaces;
using StudentFeeLedger.Application.Modules.Reports.Services;

namespace StudentFeeLedger.UnitTests;

public class ReportsServiceTests
{
    private sealed class FakeReportsRepository : IReportsRepository
    {
        public DateTimeOffset? CapturedStartUtc { get; private set; }
        public DateTimeOffset? CapturedEndUtc { get; private set; }

        public Task<BranchDueReportDto?> GetBranchDueReportAsync(
            Guid branchId,
            CancellationToken cancellationToken = default)
            => Task.FromResult<BranchDueReportDto?>(new BranchDueReportDto(
                branchId,
                "Dhaka Main",
                2,
                15250,
                [new BranchDueProgramDto(Guid.NewGuid(), "Web Development", 2, 15250)]));

        public Task<DailyCollectionReportDto?> GetDailyCollectionAsync(
            Guid branchId,
            DateTimeOffset startUtc,
            DateTimeOffset endUtc,
            string dateString,
            int page = 1,
            int pageSize = 50,
            CancellationToken cancellationToken = default)
        {
            CapturedStartUtc = startUtc;
            CapturedEndUtc = endUtc;

            return Task.FromResult<DailyCollectionReportDto?>(new DailyCollectionReportDto(
                branchId,
                "Dhaka Main",
                dateString,
                15000,
                5000,
                10000,
                page,
                pageSize,
                0,
                0,
                [],
                []));
        }
    }

    [Fact]
    public void GetUtcRangeForDhakaDate_ConvertsMidnightBoundariesToUtc()
    {
        // 2026-12-07 00:00:00 +06:00 == 2026-12-06 18:00:00 UTC
        // 2026-12-08 00:00:00 +06:00 == 2026-12-07 18:00:00 UTC
        var (startUtc, endUtc) = BangladeshTimeZoneHelper.GetUtcRangeForDhakaDate(new DateOnly(2026, 12, 7));

        Assert.Equal(new DateTimeOffset(2026, 12, 6, 18, 0, 0, TimeSpan.Zero), startUtc);
        Assert.Equal(new DateTimeOffset(2026, 12, 7, 18, 0, 0, TimeSpan.Zero), endUtc);
    }

    [Fact]
    public async Task GetDailyCollectionAsync_PassesDhakaUtcBoundariesToRepository()
    {
        var repo = new FakeReportsRepository();
        var sut = new ReportsService(repo);
        var branchId = Guid.NewGuid();

        var report = await sut.GetDailyCollectionAsync(branchId, new DateOnly(2026, 12, 7));

        Assert.Equal("2026-12-07", report.Date);
        Assert.Equal(10000L, report.NetCollection);
        Assert.Equal(new DateTimeOffset(2026, 12, 6, 18, 0, 0, TimeSpan.Zero), repo.CapturedStartUtc);
        Assert.Equal(new DateTimeOffset(2026, 12, 7, 18, 0, 0, TimeSpan.Zero), repo.CapturedEndUtc);
    }

    [Fact]
    public async Task GetBranchDueReportAsync_ReturnsBranchSummary()
    {
        var repo = new FakeReportsRepository();
        var sut = new ReportsService(repo);
        var branchId = Guid.NewGuid();

        var report = await sut.GetBranchDueReportAsync(branchId);

        Assert.Equal(branchId, report.BranchId);
        Assert.Equal(2, report.TotalStudents);
        Assert.Equal(15250L, report.TotalDue);
        Assert.Single(report.Programs);
    }
}
