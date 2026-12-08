using StudentFeeLedger.Domain.Common;

namespace StudentFeeLedger.Domain.Modules.Payments.Exceptions;

public sealed class PaymentExceedsDueException : DomainException
{
    public PaymentExceedsDueException(long requestedAmount, long currentDue)
        : base(
            $"Payment amount ({requestedAmount}) exceeds current due ({currentDue}).",
            "PAYMENT_EXCEEDS_DUE")
    {
    }
}

public sealed class IdempotencyConflictException : DomainException
{
    public IdempotencyConflictException(string idempotencyKey)
        : base(
            $"Idempotency key '{idempotencyKey}' was already used with a different request payload.",
            "IDEMPOTENCY_CONFLICT")
    {
    }
}
