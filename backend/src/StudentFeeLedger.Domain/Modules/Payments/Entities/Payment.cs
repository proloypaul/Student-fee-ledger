using StudentFeeLedger.Domain.Common;
using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Admission.Entities;

namespace StudentFeeLedger.Domain.Modules.Payments.Entities;

public class Payment : BaseEntity
{
    public Guid EnrollmentId { get; private set; }
    public Enrollment Enrollment { get; private set; } = null!;

    public Guid BranchId { get; private set; }
    public Branch Branch { get; private set; } = null!;

    public long Amount { get; private set; }
    public string ReceiptNumber { get; private set; } = string.Empty;
    public string PaymentMethod { get; private set; } = string.Empty;
    public DateTimeOffset PaidAt { get; private set; } = DateTimeOffset.UtcNow;
    public string? Notes { get; private set; }

    public PaymentReversal? Reversal { get; private set; }

    private Payment() { }

    public Payment(
        Guid enrollmentId,
        Guid branchId,
        long amount,
        string receiptNumber,
        string paymentMethod,
        string? notes = null)
    {
        if (amount <= 0)
            throw new DomainException("Payment amount must be greater than zero.", "INVALID_PAYMENT_AMOUNT");
        if (string.IsNullOrWhiteSpace(receiptNumber))
            throw new DomainException("Receipt number is required.", "RECEIPT_NUMBER_REQUIRED");
        if (string.IsNullOrWhiteSpace(paymentMethod))
            throw new DomainException("Payment method is required.", "PAYMENT_METHOD_REQUIRED");

        EnrollmentId = enrollmentId;
        BranchId = branchId;
        Amount = amount;
        ReceiptNumber = receiptNumber.Trim();
        PaymentMethod = paymentMethod.Trim();
        Notes = notes?.Trim();
    }
}
