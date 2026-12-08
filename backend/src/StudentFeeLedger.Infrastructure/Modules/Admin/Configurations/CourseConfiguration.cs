using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentFeeLedger.Domain.Modules.Admin.Entities;

namespace StudentFeeLedger.Infrastructure.Modules.Admin.Configurations;

public sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("courses", t =>
            t.HasCheckConstraint("ck_courses_fee_non_negative", "\"Fee\" >= 0"));

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Fee).HasColumnType("bigint").IsRequired();

        builder.HasIndex(x => x.Code).IsUnique();
    }
}
