using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentFeeLedger.Domain.Modules.Admin.Entities;

namespace StudentFeeLedger.Infrastructure.Modules.Admin.Configurations;

public sealed class ProgramCourseConfiguration : IEntityTypeConfiguration<ProgramCourse>
{
    public void Configure(EntityTypeBuilder<ProgramCourse> builder)
    {
        builder.ToTable("program_courses");
        builder.HasKey(x => new { x.ProgramId, x.CourseId });

        builder.HasOne(x => x.Program)
            .WithMany(p => p.ProgramCourses)
            .HasForeignKey(x => x.ProgramId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Course)
            .WithMany(c => c.ProgramCourses)
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
