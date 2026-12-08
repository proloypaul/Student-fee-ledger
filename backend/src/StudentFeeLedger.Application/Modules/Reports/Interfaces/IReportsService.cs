using StudentFeeLedger.Application.Modules.Reports.DTOs;

namespace StudentFeeLedger.Application.Modules.Reports.Interfaces;

public interface IReportsService
{
    Task<DailyCollectionReportDto> GetDailyCollectionAsync(
        Guid branchId,
        DateOnly date,
        CancellationToken cancellationToken = default);
}
