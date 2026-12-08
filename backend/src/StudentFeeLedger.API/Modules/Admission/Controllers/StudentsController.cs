using Microsoft.AspNetCore.Mvc;
using StudentFeeLedger.Application.Common.Models;
using StudentFeeLedger.Application.Modules.Admission.DTOs;
using StudentFeeLedger.Application.Modules.Admission.Interfaces;
using StudentFeeLedger.Application.Modules.Students.DTOs;
using StudentFeeLedger.Application.Modules.Students.Interfaces;

namespace StudentFeeLedger.API.Modules.Admission.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StudentsController : ControllerBase
{
    private readonly IAdmissionService _admissionService;
    private readonly IStudentLedgerService _studentLedgerService;

    public StudentsController(
        IAdmissionService admissionService,
        IStudentLedgerService studentLedgerService)
    {
        _admissionService = admissionService;
        _studentLedgerService = studentLedgerService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<AdmitStudentResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Admit([FromBody] AdmitStudentRequest request, CancellationToken cancellationToken)
    {
        var result = await _admissionService.AdmitStudentAsync(request, cancellationToken);
        return Created($"/api/students/{result.StudentId}", ApiResponse<AdmitStudentResponse>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<StudentListItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string sortBy = "createdAt",
        [FromQuery] string sortDir = "desc",
        CancellationToken cancellationToken = default)
    {
        var result = await _studentLedgerService.GetStudentsAsync(
            new StudentListQuery(search, page, pageSize, sortBy, sortDir),
            cancellationToken);
        return Ok(ApiResponse<PagedResult<StudentListItemDto>>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpGet("{studentId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<StudentDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid studentId, CancellationToken cancellationToken)
    {
        var result = await _studentLedgerService.GetStudentDetailsAsync(studentId, cancellationToken);
        return Ok(ApiResponse<StudentDetailsDto>.Ok(result, HttpContext.TraceIdentifier));
    }
}
