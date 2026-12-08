using StudentFeeLedger.Domain.Common;

namespace StudentFeeLedger.Domain.Modules.Payments.Entities;

public class IdempotencyRecord : BaseEntity
{
    public string IdempotencyKey { get; private set; } = string.Empty;
    public string Scope { get; private set; } = string.Empty;
    public string RequestHash { get; private set; } = string.Empty;
    public int ResponseStatusCode { get; private set; }
    public string ResponseBody { get; private set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; private set; }

    private IdempotencyRecord() { }

    public IdempotencyRecord(
        string idempotencyKey,
        string scope,
        string requestHash,
        int responseStatusCode,
        string responseBody,
        DateTimeOffset expiresAt)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new DomainException("Idempotency key is required.", "IDEMPOTENCY_KEY_REQUIRED");
        if (string.IsNullOrWhiteSpace(scope))
            throw new DomainException("Idempotency scope is required.", "IDEMPOTENCY_SCOPE_REQUIRED");

        IdempotencyKey = idempotencyKey.Trim();
        Scope = scope.Trim();
        RequestHash = requestHash;
        ResponseStatusCode = responseStatusCode;
        ResponseBody = responseBody;
        ExpiresAt = expiresAt;
    }
}
