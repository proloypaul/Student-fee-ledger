using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentFeeLedger.Domain.Modules.Payments.Entities;

namespace StudentFeeLedger.Infrastructure.Modules.Payments.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments", t =>
            t.HasCheckConstraint("ck_payments_amount_positive", "\"Amount\" > 0"));

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount).HasColumnType("bigint").IsRequired();
        builder.Property(x => x.ReceiptNumber).HasMaxLength(50).IsRequired();
        builder.Property(x => x.PaymentMethod).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(500);

        builder.HasIndex(x => x.ReceiptNumber).IsUnique();
        builder.HasIndex(x => x.EnrollmentId);
        builder.HasIndex(x => x.BranchId);
        builder.HasIndex(x => new { x.BranchId, x.PaidAt });

        builder.HasOne(x => x.Enrollment)
            .WithMany(e => e.Payments)
            .HasForeignKey(x => x.EnrollmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Branch)
            .WithMany(b => b.Payments)
            .HasForeignKey(x => x.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
