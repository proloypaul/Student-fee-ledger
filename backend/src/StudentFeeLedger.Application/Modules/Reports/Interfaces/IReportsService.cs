using StudentFeeLedger.Application.Modules.Reports.DTOs;

namespace StudentFeeLedger.Application.Modules.Reports.Interfaces;

public interface IReportsService
{
    Task<BranchDueReportDto> GetBranchDueReportAsync(
        Guid branchId,
        CancellationToken cancellationToken = default);

    Task<DailyCollectionReportDto> GetDailyCollectionAsync(
        Guid branchId,
        DateOnly date,
        int page = 1,
        int pageSize = 50,
        CancellationToken cancellationToken = default);
}
