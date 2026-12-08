using Microsoft.AspNetCore.Mvc;
using StudentFeeLedger.Application.Common.Models;
using StudentFeeLedger.Application.Modules.Admin.DTOs;
using StudentFeeLedger.Application.Modules.Admin.Interfaces;

namespace StudentFeeLedger.API.Modules.Admin.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CoursesController : ControllerBase
{
    private readonly IAdminService _adminService;

    public CoursesController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<CourseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _adminService.GetCoursesAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<CourseDto>>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpPatch("{courseId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<CourseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateFee(
        Guid courseId,
        [FromBody] UpdateCourseFeeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _adminService.UpdateCourseFeeAsync(courseId, request, cancellationToken);
        return Ok(ApiResponse<CourseDto>.Ok(result, HttpContext.TraceIdentifier));
    }
}
