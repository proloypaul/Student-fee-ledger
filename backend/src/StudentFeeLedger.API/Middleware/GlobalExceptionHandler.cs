using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using StudentFeeLedger.Application.Common.Models;
using StudentFeeLedger.Domain.Common;
using StudentFeeLedger.Domain.Modules.Payments.Exceptions;

namespace StudentFeeLedger.API.Middleware;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        var (statusCode, code, message) = exception switch
        {
            PaymentExceedsDueException exceedsEx => (StatusCodes.Status422UnprocessableEntity, exceedsEx.Code, exceedsEx.Message),
            IdempotencyConflictException conflictEx => (StatusCodes.Status409Conflict, conflictEx.Code, conflictEx.Message),
            PaymentAlreadyReversedException reversedEx => (StatusCodes.Status409Conflict, reversedEx.Code, reversedEx.Message),
            DomainException domainEx => (StatusCodes.Status400BadRequest, domainEx.Code, domainEx.Message),
            ArgumentException argEx => (StatusCodes.Status400BadRequest, "INVALID_ARGUMENT", argEx.Message),
            KeyNotFoundException notFoundEx => (StatusCodes.Status404NotFound, "NOT_FOUND", notFoundEx.Message),
            _ => (StatusCodes.Status500InternalServerError, "INTERNAL_SERVER_ERROR", "An unexpected error occurred.")
        };

        if (statusCode >= 500)
        {
            _logger.LogError(exception, "Unhandled exception occurred. TraceId: {TraceId}", traceId);
        }
        else
        {
            _logger.LogWarning(exception, "Handled domain/client exception ({Code}). TraceId: {TraceId}", code, traceId);
        }

        httpContext.Response.StatusCode = statusCode;
        var response = ApiResponse<object>.Fail(code, message, traceId: traceId);
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}
