using Microsoft.AspNetCore.Mvc;
using StudentFeeLedger.Application.Common.Models;
using StudentFeeLedger.Application.Modules.Reports.DTOs;
using StudentFeeLedger.Application.Modules.Reports.Interfaces;
using StudentFeeLedger.Application.Modules.Reports.Services;

namespace StudentFeeLedger.API.Modules.Reports.Controllers;

[ApiController]
[Route("api/branches/{branchId:guid}/collections")]
public sealed class ReportsController : ControllerBase
{
    private readonly IReportsService _reportsService;

    public ReportsController(IReportsService reportsService)
    {
        _reportsService = reportsService;
    }

    [HttpGet("/api/branches/{branchId:guid}/due-report")]
    [ProducesResponseType(typeof(ApiResponse<BranchDueReportDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBranchDueReport(
        Guid branchId,
        CancellationToken cancellationToken)
    {
        var result = await _reportsService.GetBranchDueReportAsync(branchId, cancellationToken);
        return Ok(ApiResponse<BranchDueReportDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<DailyCollectionReportDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDailyCollection(
        Guid branchId,
        [FromQuery] DateOnly? date,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var effectiveDate = date ?? BangladeshTimeZoneHelper.GetCurrentDhakaDate();
        var result = await _reportsService.GetDailyCollectionAsync(branchId, effectiveDate, page, pageSize, cancellationToken);
        return Ok(ApiResponse<DailyCollectionReportDto>.Ok(result, HttpContext.TraceIdentifier));
    }
}
