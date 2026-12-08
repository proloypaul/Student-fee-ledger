using StudentFeeLedger.Application.Modules.Payments.Interfaces;
using StudentFeeLedger.Domain.Common;

namespace StudentFeeLedger.Application.Modules.Payments.Services;

public sealed class FinancialCalculationService : IFinancialCalculationService
{
    public FeeCalculationResult CalculateAdmissionFees(IEnumerable<long> courseFees, decimal discountPercent)
    {
        if (discountPercent < 0m || discountPercent > 100m)
        {
            throw new DomainException("Discount percentage must be between 0 and 100.", "INVALID_DISCOUNT_PERCENT");
        }

        if (decimal.Round(discountPercent, 2) != discountPercent)
        {
            throw new DomainException("Discount percentage supports at most two decimal places.", "INVALID_DISCOUNT_PRECISION");
        }

        long totalFee = 0;
        foreach (var fee in courseFees)
        {
            if (fee < 0)
            {
                throw new DomainException("Course fee must be non-negative.", "INVALID_COURSE_FEE");
            }
            totalFee += fee;
        }

        var rawDiscount = (totalFee * discountPercent) / 100m;
        var discountAmount = (long)Math.Round(rawDiscount, 0, MidpointRounding.AwayFromZero);
        var totalPayable = totalFee - discountAmount;

        return new FeeCalculationResult(totalFee, discountPercent, discountAmount, totalPayable);
    }

    public IReadOnlyList<CourseDiscountAllocation> AllocateCourseDiscounts(
        IReadOnlyList<(Guid CourseId, string CourseName, long Fee)> courses,
        long totalFee,
        long totalDiscount)
    {
        if (courses.Count == 0 || totalFee == 0 || totalDiscount == 0)
        {
            return courses
                .Select(c => new CourseDiscountAllocation(c.CourseId, c.CourseName, c.Fee, 0L, c.Fee))
                .ToList();
        }

        var allocations = new long[courses.Count];
        var remainders = new (int Index, decimal Remainder)[courses.Count];
        long allocatedSum = 0;

        for (var i = 0; i < courses.Count; i++)
        {
            var exactShare = (courses[i].Fee * (decimal)totalDiscount) / totalFee;
            var floorShare = (long)Math.Floor(exactShare);
            allocations[i] = floorShare;
            allocatedSum += floorShare;
            remainders[i] = (i, exactShare - floorShare);
        }

        var remaining = totalDiscount - allocatedSum;
        foreach (var item in remainders.OrderByDescending(r => r.Remainder).ThenBy(r => r.Index))
        {
            if (remaining <= 0) break;
            allocations[item.Index] += 1;
            remaining -= 1;
        }

        var result = new List<CourseDiscountAllocation>(courses.Count);
        for (var i = 0; i < courses.Count; i++)
        {
            var c = courses[i];
            var discount = allocations[i];
            result.Add(new CourseDiscountAllocation(c.CourseId, c.CourseName, c.Fee, discount, c.Fee - discount));
        }

        return result;
    }

    public long CalculateDue(long totalPayable, IEnumerable<(long Amount, bool IsReversed)> payments)
    {
        if (totalPayable < 0)
        {
            throw new DomainException("Total payable must be non-negative.", "INVALID_TOTAL_PAYABLE");
        }

        long validPayments = 0;
        foreach (var (amount, isReversed) in payments)
        {
            if (amount <= 0)
            {
                throw new DomainException("Payment amount must be greater than zero.", "INVALID_PAYMENT_AMOUNT");
            }

            if (!isReversed)
            {
                validPayments += amount;
            }
        }

        return totalPayable - validPayments;
    }
}
