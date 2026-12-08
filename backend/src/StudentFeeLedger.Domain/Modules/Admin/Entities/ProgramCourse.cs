namespace StudentFeeLedger.Domain.Modules.Admin.Entities;

public class ProgramCourse
{
    public Guid ProgramId { get; private set; }
    public Program Program { get; private set; } = null!;

    public Guid CourseId { get; private set; }
    public Course Course { get; private set; } = null!;

    private ProgramCourse() { }

    public ProgramCourse(Guid programId, Guid courseId)
    {
        ProgramId = programId;
        CourseId = courseId;
    }
}
