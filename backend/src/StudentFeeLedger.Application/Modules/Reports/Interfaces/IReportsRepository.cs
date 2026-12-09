using StudentFeeLedger.Application.Modules.Reports.DTOs;

namespace StudentFeeLedger.Application.Modules.Reports.Interfaces;

public interface IReportsRepository
{
    Task<DailyCollectionReportDto?> GetDailyCollectionAsync(
        Guid branchId,
        DateTimeOffset startUtc,
        DateTimeOffset endUtc,
        string dateString,
        int page = 1,
        int pageSize = 50,
        CancellationToken cancellationToken = default);
}
