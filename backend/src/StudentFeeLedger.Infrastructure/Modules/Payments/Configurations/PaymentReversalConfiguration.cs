using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentFeeLedger.Domain.Modules.Payments.Entities;

namespace StudentFeeLedger.Infrastructure.Modules.Payments.Configurations;

public sealed class PaymentReversalConfiguration : IEntityTypeConfiguration<PaymentReversal>
{
    public void Configure(EntityTypeBuilder<PaymentReversal> builder)
    {
        builder.ToTable("payment_reversals");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reason).HasMaxLength(500).IsRequired();
        builder.Property(x => x.ReversedBy).HasMaxLength(150);

        builder.HasIndex(x => x.PaymentId).IsUnique();
        builder.HasIndex(x => x.ReversedAt);

        builder.HasOne(x => x.Payment)
            .WithOne(p => p.Reversal)
            .HasForeignKey<PaymentReversal>(x => x.PaymentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
