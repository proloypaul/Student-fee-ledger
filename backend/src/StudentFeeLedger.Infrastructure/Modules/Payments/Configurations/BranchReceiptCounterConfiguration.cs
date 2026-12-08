using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentFeeLedger.Domain.Modules.Payments.Entities;

namespace StudentFeeLedger.Infrastructure.Modules.Payments.Configurations;

public sealed class BranchReceiptCounterConfiguration : IEntityTypeConfiguration<BranchReceiptCounter>
{
    public void Configure(EntityTypeBuilder<BranchReceiptCounter> builder)
    {
        builder.ToTable("branch_receipt_counters");
        builder.HasKey(x => x.BranchId);

        builder.Property(x => x.LastSequence).HasColumnType("bigint").IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne(x => x.Branch)
            .WithOne(b => b.ReceiptCounter)
            .HasForeignKey<BranchReceiptCounter>(x => x.BranchId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
