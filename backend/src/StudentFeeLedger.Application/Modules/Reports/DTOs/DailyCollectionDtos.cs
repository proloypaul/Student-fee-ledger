namespace StudentFeeLedger.Application.Modules.Reports.DTOs;

public sealed record DailyCollectionPaymentDto(
    Guid PaymentId,
    string ReceiptNumber,
    string StudentName,
    string StudentCode,
    long Amount,
    string PaymentMethod,
    DateTimeOffset ReceivedAt);

public sealed record DailyCollectionReversalDto(
    Guid ReversalId,
    Guid PaymentId,
    string ReceiptNumber,
    string StudentName,
    string StudentCode,
    long Amount,
    string Reason,
    DateTimeOffset ReversedAt);

public sealed record DailyCollectionReportDto(
    Guid BranchId,
    string BranchName,
    string Date,
    long TotalPayments,
    long TotalReversals,
    long NetCollection,
    int Page,
    int PageSize,
    int TotalPaymentsCount,
    int TotalReversalsCount,
    IReadOnlyList<DailyCollectionPaymentDto> Payments,
    IReadOnlyList<DailyCollectionReversalDto> Reversals);
