using StudentFeeLedger.Application.Modules.Payments.DTOs;

namespace StudentFeeLedger.Application.Modules.Payments.Interfaces;

public interface IPaymentService
{
    Task<PaymentReceiptDto> ProcessPaymentAsync(
        Guid studentId,
        CreatePaymentRequest request,
        CancellationToken cancellationToken = default);

    Task<PaymentReversalDto> ReversePaymentAsync(
        Guid paymentId,
        ReversePaymentRequest request,
        CancellationToken cancellationToken = default);
}
