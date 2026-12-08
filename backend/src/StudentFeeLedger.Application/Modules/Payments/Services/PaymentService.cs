using System.Security.Cryptography;
using System.Text;
using StudentFeeLedger.Application.Modules.Payments.DTOs;
using StudentFeeLedger.Application.Modules.Payments.Interfaces;
using StudentFeeLedger.Domain.Common;

namespace StudentFeeLedger.Application.Modules.Payments.Services;

public sealed class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _repository;

    public PaymentService(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public Task<PaymentReceiptDto> ProcessPaymentAsync(
        Guid studentId,
        CreatePaymentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
        {
            throw new DomainException("Payment amount must be greater than zero.", "INVALID_PAYMENT_AMOUNT");
        }

        if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            throw new DomainException("Idempotency key is required.", "IDEMPOTENCY_KEY_REQUIRED");
        }

        var effectivePaidAt = (request.ReceivedAt ?? DateTimeOffset.UtcNow).ToUniversalTime();
        if (effectivePaidAt > DateTimeOffset.UtcNow.AddMinutes(1))
        {
            throw new DomainException("Payment receivedAt cannot be in the future.", "FUTURE_RECEIVED_AT");
        }

        var method = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "Cash" : request.PaymentMethod.Trim();
        var normalizedRequest = request with { PaymentMethod = method };
        var requestHash = ComputeRequestHash(studentId, normalizedRequest);

        return _repository.ProcessPaymentAtomicallyAsync(
            studentId,
            normalizedRequest,
            requestHash,
            effectivePaidAt,
            cancellationToken);
    }

    public Task<PaymentReversalDto> ReversePaymentAsync(
        Guid paymentId,
        ReversePaymentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new DomainException("Reversal reason is required.", "REVERSAL_REASON_REQUIRED");
        }

        return _repository.ReversePaymentAtomicallyAsync(
            paymentId,
            request.Reason.Trim(),
            request.ReversedBy?.Trim(),
            cancellationToken);
    }

    private static string ComputeRequestHash(Guid studentId, CreatePaymentRequest request)
    {
        var raw = $"{studentId:N}|{request.BranchId:N}|{request.Amount}|{request.PaymentMethod}|{request.ReceivedAt?.ToUniversalTime():O}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes);
    }
}
