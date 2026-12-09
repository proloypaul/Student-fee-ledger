using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentFeeLedger.Domain.Modules.Admission.Entities;

namespace StudentFeeLedger.Infrastructure.Modules.Admission.Configurations;

public sealed class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("enrollments", t =>
        {
            t.HasCheckConstraint("ck_enrollments_discount_percent_range", "\"DiscountPercent\" >= 0 AND \"DiscountPercent\" <= 100");
            t.HasCheckConstraint("ck_enrollments_total_fee_non_negative", "\"TotalFee\" >= 0");
            t.HasCheckConstraint("ck_enrollments_total_payable_non_negative", "\"TotalPayable\" >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TotalFee).HasColumnType("bigint").IsRequired();
        builder.Property(x => x.DiscountPercent).HasColumnType("numeric(5,2)").IsRequired();
        builder.Property(x => x.DiscountAmount).HasColumnType("bigint").IsRequired();
        builder.Property(x => x.TotalPayable).HasColumnType("bigint").IsRequired();

        builder.HasIndex(x => x.StudentId);
        builder.HasIndex(x => x.BranchId);
        builder.HasIndex(x => new { x.BranchId, x.ProgramId });
        builder.HasIndex(x => x.ProgramId);

        builder.HasOne(x => x.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Branch)
            .WithMany(b => b.Enrollments)
            .HasForeignKey(x => x.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Program)
            .WithMany()
            .HasForeignKey(x => x.ProgramId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
