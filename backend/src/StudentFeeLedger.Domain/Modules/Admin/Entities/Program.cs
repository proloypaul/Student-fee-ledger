using StudentFeeLedger.Domain.Common;

namespace StudentFeeLedger.Domain.Modules.Admin.Entities;

public class Program : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;

    public ICollection<ProgramCourse> ProgramCourses { get; private set; } = new List<ProgramCourse>();

    private Program() { }

    public Program(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Program name is required.", "PROGRAM_NAME_REQUIRED");

        Name = name.Trim();
        Description = description?.Trim();
    }
}
