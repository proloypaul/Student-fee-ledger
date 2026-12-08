using StudentFeeLedger.Application.Modules.Payments.Services;
using StudentFeeLedger.Domain.Common;

namespace StudentFeeLedger.UnitTests;

public class FinancialCalculationServiceTests
{
    private readonly FinancialCalculationService _sut = new();

    [Fact]
    public void CalculateAdmissionFees_RoundsDiscountAwayFromZero()
    {
        // TotalFee = 1005, DiscountPercent = 10% => 100.5 => AwayFromZero = 101, Payable = 904
        var result = _sut.CalculateAdmissionFees([500L, 505L], 10m);

        Assert.Equal(1005L, result.TotalFee);
        Assert.Equal(10m, result.DiscountPercent);
        Assert.Equal(101L, result.DiscountAmount);
        Assert.Equal(904L, result.TotalPayable);
    }

    [Fact]
    public void CalculateAdmissionFees_ZeroAndFullDiscount_WorkCorrectly()
    {
        var zero = _sut.CalculateAdmissionFees([1000L, 2000L], 0m);
        Assert.Equal(0L, zero.DiscountAmount);
        Assert.Equal(3000L, zero.TotalPayable);

        var full = _sut.CalculateAdmissionFees([1000L, 2000L], 100m);
        Assert.Equal(3000L, full.DiscountAmount);
        Assert.Equal(0L, full.TotalPayable);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    public void CalculateAdmissionFees_InvalidDiscountRange_ThrowsDomainException(decimal discountPercent)
    {
        Assert.Throws<DomainException>(() => _sut.CalculateAdmissionFees([1000L], discountPercent));
    }

    [Fact]
    public void CalculateAdmissionFees_MoreThanTwoDecimals_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => _sut.CalculateAdmissionFees([1000L], 10.123m));
    }

    [Fact]
    public void CalculateAdmissionFees_NegativeCourseFee_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => _sut.CalculateAdmissionFees([1000L, -1L], 10m));
    }

    [Fact]
    public void CalculateDue_ExcludesReversedPayments()
    {
        var payments = new List<(long Amount, bool IsReversed)>
        {
            (1000L, false),
            (500L, true),
            (300L, false)
        };

        var due = _sut.CalculateDue(2000L, payments);

        Assert.Equal(700L, due);
    }
}
