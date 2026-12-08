using StudentFeeLedger.Domain.Common;

namespace StudentFeeLedger.Domain.Modules.Payments.Entities;

public class PaymentReversal : BaseEntity
{
    public Guid PaymentId { get; private set; }
    public Payment Payment { get; private set; } = null!;

    public string Reason { get; private set; } = string.Empty;
    public DateTimeOffset ReversedAt { get; private set; } = DateTimeOffset.UtcNow;
    public string? ReversedBy { get; private set; }

    private PaymentReversal() { }

    public PaymentReversal(Guid paymentId, string reason, string? reversedBy = null)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Reversal reason is required.", "REVERSAL_REASON_REQUIRED");

        PaymentId = paymentId;
        Reason = reason.Trim();
        ReversedBy = reversedBy?.Trim();
    }
}
