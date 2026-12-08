using StudentFeeLedger.Domain.Common;
using StudentFeeLedger.Domain.Modules.Admin.Entities;

namespace StudentFeeLedger.Domain.Modules.Admission.Entities;

public class EnrollmentCourse : BaseEntity
{
    public Guid EnrollmentId { get; private set; }
    public Enrollment Enrollment { get; private set; } = null!;

    public Guid CourseId { get; private set; }
    public Course Course { get; private set; } = null!;

    public string CourseNameSnapshot { get; private set; } = string.Empty;
    public long OriginalCourseFee { get; private set; }
    public long AllocatedDiscountAmount { get; private set; }
    public long FinalPayableAmount { get; private set; }

    private EnrollmentCourse() { }

    public EnrollmentCourse(
        Guid enrollmentId,
        Guid courseId,
        string courseNameSnapshot,
        long originalCourseFee,
        long allocatedDiscountAmount,
        long finalPayableAmount)
    {
        if (string.IsNullOrWhiteSpace(courseNameSnapshot))
            throw new DomainException("Course name snapshot is required.", "COURSE_NAME_SNAPSHOT_REQUIRED");
        if (originalCourseFee < 0)
            throw new DomainException("Original course fee must be non-negative.", "INVALID_COURSE_FEE");
        if (allocatedDiscountAmount < 0 || allocatedDiscountAmount > originalCourseFee)
            throw new DomainException("Allocated discount amount is invalid.", "INVALID_DISCOUNT_AMOUNT");
        if (finalPayableAmount != originalCourseFee - allocatedDiscountAmount)
            throw new DomainException("Final payable amount must equal original fee minus allocated discount.", "INVALID_FINAL_PAYABLE");

        EnrollmentId = enrollmentId;
        CourseId = courseId;
        CourseNameSnapshot = courseNameSnapshot.Trim();
        OriginalCourseFee = originalCourseFee;
        AllocatedDiscountAmount = allocatedDiscountAmount;
        FinalPayableAmount = finalPayableAmount;
    }
}
