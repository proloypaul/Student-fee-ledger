using StudentFeeLedger.Domain.Common;

namespace StudentFeeLedger.Domain.Modules.Admin.Entities;

public class Course : BaseEntity
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public long Fee { get; private set; }
    public bool IsActive { get; private set; } = true;

    public ICollection<ProgramCourse> ProgramCourses { get; private set; } = new List<ProgramCourse>();

    private Course() { }

    public Course(string code, string name, long fee)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("Course code is required.", "COURSE_CODE_REQUIRED");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Course name is required.", "COURSE_NAME_REQUIRED");
        if (fee < 0)
            throw new DomainException("Course fee must be non-negative.", "INVALID_COURSE_FEE");

        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        Fee = fee;
    }

    public void UpdateFee(long newFee)
    {
        if (newFee < 0)
            throw new DomainException("Course fee must be non-negative.", "INVALID_COURSE_FEE");

        Fee = newFee;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
