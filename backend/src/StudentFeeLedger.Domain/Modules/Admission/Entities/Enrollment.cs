using StudentFeeLedger.Domain.Common;
using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Payments.Entities;
using StudentFeeLedger.Domain.Modules.Students.Entities;

namespace StudentFeeLedger.Domain.Modules.Admission.Entities;

public class Enrollment : BaseEntity
{
    public Guid StudentId { get; private set; }
    public Student Student { get; private set; } = null!;

    public Guid BranchId { get; private set; }
    public Branch Branch { get; private set; } = null!;

    public Guid ProgramId { get; private set; }
    public Program Program { get; private set; } = null!;

    public long TotalFee { get; private set; }
    public decimal DiscountPercent { get; private set; }
    public long DiscountAmount { get; private set; }
    public long TotalPayable { get; private set; }
    public DateTimeOffset EnrolledAt { get; private set; } = DateTimeOffset.UtcNow;

    public ICollection<EnrollmentCourse> EnrollmentCourses { get; private set; } = new List<EnrollmentCourse>();
    public ICollection<Payment> Payments { get; private set; } = new List<Payment>();

    private Enrollment() { }

    public Enrollment(
        Guid studentId,
        Guid branchId,
        Guid programId,
        long totalFee,
        decimal discountPercent,
        long discountAmount,
        long totalPayable)
    {
        if (totalFee < 0)
            throw new DomainException("Total fee must be non-negative.", "INVALID_TOTAL_FEE");
        if (discountPercent < 0 || discountPercent > 100)
            throw new DomainException("Discount percent must be between 0 and 100.", "INVALID_DISCOUNT_PERCENT");
        if (discountAmount < 0 || discountAmount > totalFee)
            throw new DomainException("Discount amount is invalid.", "INVALID_DISCOUNT_AMOUNT");
        if (totalPayable != totalFee - discountAmount)
            throw new DomainException("Total payable must equal total fee minus discount amount.", "INVALID_TOTAL_PAYABLE");

        StudentId = studentId;
        BranchId = branchId;
        ProgramId = programId;
        TotalFee = totalFee;
        DiscountPercent = discountPercent;
        DiscountAmount = discountAmount;
        TotalPayable = totalPayable;
    }
}
