namespace StudentFeeLedger.Application.Modules.Payments.Interfaces;

public sealed record FeeCalculationResult(
    long TotalFee,
    decimal DiscountPercent,
    long DiscountAmount,
    long TotalPayable);

public interface IFinancialCalculationService
{
    FeeCalculationResult CalculateAdmissionFees(IEnumerable<long> courseFees, decimal discountPercent);
    long CalculateDue(long totalPayable, IEnumerable<(long Amount, bool IsReversed)> payments);
}
