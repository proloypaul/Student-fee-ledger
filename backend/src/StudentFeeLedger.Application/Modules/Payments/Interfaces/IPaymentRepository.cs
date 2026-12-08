using StudentFeeLedger.Application.Modules.Payments.DTOs;

namespace StudentFeeLedger.Application.Modules.Payments.Interfaces;

public interface IPaymentRepository
{
    Task<PaymentReceiptDto> ProcessPaymentAtomicallyAsync(
        Guid studentId,
        CreatePaymentRequest request,
        string requestHash,
        DateTimeOffset effectivePaidAt,
        CancellationToken cancellationToken = default);

    Task<PaymentReversalDto> ReversePaymentAtomicallyAsync(
        Guid paymentId,
        string reason,
        string? reversedBy,
        CancellationToken cancellationToken = default);
}
