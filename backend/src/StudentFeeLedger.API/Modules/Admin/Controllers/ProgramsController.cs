using Microsoft.AspNetCore.Mvc;
using StudentFeeLedger.Application.Common.Models;
using StudentFeeLedger.Application.Modules.Admin.DTOs;
using StudentFeeLedger.Application.Modules.Admin.Interfaces;

namespace StudentFeeLedger.API.Modules.Admin.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProgramsController : ControllerBase
{
    private readonly IAdminService _adminService;

    public ProgramsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ProgramDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProgramRequest request, CancellationToken cancellationToken)
    {
        var result = await _adminService.CreateProgramAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = result.ProgramId }, ApiResponse<ProgramDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ProgramDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _adminService.GetProgramsAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ProgramDto>>.Ok(result, HttpContext.TraceIdentifier));
    }
}
