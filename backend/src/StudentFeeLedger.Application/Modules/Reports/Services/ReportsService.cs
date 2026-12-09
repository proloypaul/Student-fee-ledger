using StudentFeeLedger.Application.Modules.Reports.DTOs;
using StudentFeeLedger.Application.Modules.Reports.Interfaces;

namespace StudentFeeLedger.Application.Modules.Reports.Services;

public sealed class ReportsService : IReportsService
{
    private readonly IReportsRepository _repository;

    public ReportsService(IReportsRepository repository)
    {
        _repository = repository;
    }

    public async Task<BranchDueReportDto> GetBranchDueReportAsync(
        Guid branchId,
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetBranchDueReportAsync(branchId, cancellationToken)
            ?? throw new KeyNotFoundException($"Branch '{branchId}' was not found.");
    }

    public async Task<DailyCollectionReportDto> GetDailyCollectionAsync(
        Guid branchId,
        DateOnly date,
        int page = 1,
        int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var normalizedPage = page < 1 ? 1 : page;
        var normalizedPageSize = pageSize is < 1 or > 200 ? 50 : pageSize;
        var (startUtc, endUtc) = BangladeshTimeZoneHelper.GetUtcRangeForDhakaDate(date);
        var dateString = date.ToString("yyyy-MM-dd");

        return await _repository.GetDailyCollectionAsync(
                branchId, startUtc, endUtc, dateString, normalizedPage, normalizedPageSize, cancellationToken)
            ?? throw new KeyNotFoundException($"Branch '{branchId}' was not found.");
    }
}
