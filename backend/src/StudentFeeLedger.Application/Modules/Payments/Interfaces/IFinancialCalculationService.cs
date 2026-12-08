namespace StudentFeeLedger.Application.Modules.Payments.Interfaces;

public sealed record FeeCalculationResult(
    long TotalFee,
    decimal DiscountPercent,
    long DiscountAmount,
    long TotalPayable);

public sealed record CourseDiscountAllocation(
    Guid CourseId,
    string CourseName,
    long OriginalFee,
    long AllocatedDiscount,
    long FinalPayable);

public interface IFinancialCalculationService
{
    FeeCalculationResult CalculateAdmissionFees(IEnumerable<long> courseFees, decimal discountPercent);
    IReadOnlyList<CourseDiscountAllocation> AllocateCourseDiscounts(
        IReadOnlyList<(Guid CourseId, string CourseName, long Fee)> courses,
        long totalFee,
        long totalDiscount);
    long CalculateDue(long totalPayable, IEnumerable<(long Amount, bool IsReversed)> payments);
}
