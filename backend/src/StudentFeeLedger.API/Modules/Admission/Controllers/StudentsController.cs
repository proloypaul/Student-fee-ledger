using Microsoft.AspNetCore.Mvc;
using StudentFeeLedger.Application.Common.Models;
using StudentFeeLedger.Application.Modules.Admission.DTOs;
using StudentFeeLedger.Application.Modules.Admission.Interfaces;

namespace StudentFeeLedger.API.Modules.Admission.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StudentsController : ControllerBase
{
    private readonly IAdmissionService _admissionService;

    public StudentsController(IAdmissionService admissionService)
    {
        _admissionService = admissionService;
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
}
