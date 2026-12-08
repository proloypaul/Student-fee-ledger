using System.ComponentModel.DataAnnotations;

namespace StudentFeeLedger.Application.Modules.Payments.DTOs;

public sealed record CreatePaymentRequest(
    [Required] Guid BranchId,
    [Range(1, long.MaxValue, ErrorMessage = "Payment amount must be greater than zero.")] long Amount,
    DateTimeOffset? ReceivedAt,
    [Required, StringLength(100, MinimumLength = 1)] string IdempotencyKey,
    [StringLength(30)] string PaymentMethod = "Cash",
    [StringLength(500)] string? Notes = null);

public sealed record PaymentReceiptDto(
    Guid PaymentId,
    Guid StudentId,
    Guid EnrollmentId,
    Guid BranchId,
    string BranchName,
    string ReceiptNumber,
    long Amount,
    string PaymentMethod,
    DateTimeOffset PaidAt,
    long RemainingDue);

public sealed record ReversePaymentRequest(
    [Required, StringLength(500, MinimumLength = 3)] string Reason,
    [StringLength(150)] string? ReversedBy = null);

public sealed record PaymentReversalDto(
    Guid ReversalId,
    Guid PaymentId,
    string ReceiptNumber,
    long Amount,
    string Reason,
    DateTimeOffset ReversedAt,
    long NewDue);
