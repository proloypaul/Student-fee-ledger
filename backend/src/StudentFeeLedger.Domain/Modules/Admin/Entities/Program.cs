using StudentFeeLedger.Domain.Common;

namespace StudentFeeLedger.Domain.Modules.Admin.Entities;

public class Program : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTimeOffset StartDate { get; private set; }
    public DateTimeOffset? EndDate { get; private set; }
    public bool IsActive { get; private set; } = true;

    public ICollection<ProgramCourse> ProgramCourses { get; private set; } = new List<ProgramCourse>();

    private Program() { }

    public Program(string name, string? description = null, DateTimeOffset? startDate = null, DateTimeOffset? endDate = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Program name is required.", "PROGRAM_NAME_REQUIRED");
        if (endDate.HasValue && startDate.HasValue && endDate.Value < startDate.Value)
            throw new DomainException("Program end date cannot be earlier than start date.", "INVALID_PROGRAM_DATES");

        Name = name.Trim();
        Description = description?.Trim();
        StartDate = startDate ?? DateTimeOffset.UtcNow;
        EndDate = endDate;
    }
}
