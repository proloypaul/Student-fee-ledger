using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using StudentFeeLedger.Application.Common.Models;

namespace StudentFeeLedger.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HealthController : ControllerBase
{
    private readonly HealthCheckService _healthCheckService;
    private readonly IWebHostEnvironment _environment;

    public HealthController(HealthCheckService healthCheckService, IWebHostEnvironment environment)
    {
        _healthCheckService = healthCheckService;
        _environment = environment;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var report = await _healthCheckService.CheckHealthAsync(cancellationToken);

        var payload = new
        {
            Status = report.Status.ToString(),
            Environment = _environment.EnvironmentName,
            TotalDurationMs = report.TotalDuration.TotalMilliseconds,
            Checks = report.Entries.ToDictionary(
                e => e.Key,
                e => new
                {
                    Status = e.Value.Status.ToString(),
                    DurationMs = e.Value.Duration.TotalMilliseconds,
                    Description = e.Value.Description
                })
        };

        if (report.Status == HealthStatus.Unhealthy)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                ApiResponse<object>.Fail("SERVICE_UNAVAILABLE", "One or more dependencies are unhealthy.", traceId: HttpContext.TraceIdentifier));
        }

        return Ok(ApiResponse<object>.Ok(payload, HttpContext.TraceIdentifier));
    }
}
