using Microsoft.AspNetCore.Mvc;
using StudentFeeLedger.Application.Common.Models;
using StudentFeeLedger.Application.Modules.Payments.DTOs;
using StudentFeeLedger.Application.Modules.Payments.Interfaces;

namespace StudentFeeLedger.API.Modules.Payments.Controllers;

[ApiController]
[Route("api/students/{studentId:guid}/payments")]
public sealed class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PaymentReceiptDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(
        Guid studentId,
        [FromBody] CreatePaymentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.ProcessPaymentAsync(studentId, request, cancellationToken);
        return Created(
            $"/api/students/{studentId}/payments/{result.PaymentId}",
            ApiResponse<PaymentReceiptDto>.Ok(result, HttpContext.TraceIdentifier));
    }
}
