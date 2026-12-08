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

    public async Task<DailyCollectionReportDto> GetDailyCollectionAsync(
        Guid branchId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var (startUtc, endUtc) = BangladeshTimeZoneHelper.GetUtcRangeForDhakaDate(date);
        var dateString = date.ToString("yyyy-MM-dd");

        return await _repository.GetDailyCollectionAsync(branchId, startUtc, endUtc, dateString, cancellationToken)
            ?? throw new KeyNotFoundException($"Branch '{branchId}' was not found.");
    }
}
