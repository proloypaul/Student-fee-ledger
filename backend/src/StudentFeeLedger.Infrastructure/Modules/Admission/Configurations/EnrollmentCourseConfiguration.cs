using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentFeeLedger.Domain.Modules.Admission.Entities;

namespace StudentFeeLedger.Infrastructure.Modules.Admission.Configurations;

public sealed class EnrollmentCourseConfiguration : IEntityTypeConfiguration<EnrollmentCourse>
{
    public void Configure(EntityTypeBuilder<EnrollmentCourse> builder)
    {
        builder.ToTable("enrollment_courses", t =>
            t.HasCheckConstraint("ck_enrollment_courses_original_fee_non_negative", "\"OriginalCourseFee\" >= 0"));

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CourseNameSnapshot).HasMaxLength(150).IsRequired();
        builder.Property(x => x.OriginalCourseFee).HasColumnType("bigint").IsRequired();
        builder.Property(x => x.AllocatedDiscountAmount).HasColumnType("bigint").IsRequired();
        builder.Property(x => x.FinalPayableAmount).HasColumnType("bigint").IsRequired();

        builder.HasIndex(x => new { x.EnrollmentId, x.CourseId }).IsUnique();

        builder.HasOne(x => x.Enrollment)
            .WithMany(e => e.EnrollmentCourses)
            .HasForeignKey(x => x.EnrollmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Course)
            .WithMany()
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
