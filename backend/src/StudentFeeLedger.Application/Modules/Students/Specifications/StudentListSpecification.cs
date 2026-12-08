using System.Linq.Expressions;
using StudentFeeLedger.Application.Modules.Students.DTOs;
using StudentFeeLedger.Domain.Modules.Students.Entities;

namespace StudentFeeLedger.Application.Modules.Students.Specifications;

public sealed class StudentListSpecification
{
    public Expression<Func<Student, bool>> Criteria { get; }
    public string SortBy { get; }
    public bool SortDescending { get; }
    public int Skip { get; }
    public int Take { get; }

    public StudentListSpecification(StudentListQuery query)
    {
        var term = query.Search?.Trim().ToLowerInvariant();

        Criteria = string.IsNullOrWhiteSpace(term)
            ? s => s.Enrollment != null
            : s => s.Enrollment != null &&
                   (s.FullName.ToLower().Contains(term) ||
                    s.Phone.ToLower().Contains(term) ||
                    s.StudentCode.ToLower().Contains(term));

        SortBy = query.SortBy?.ToLowerInvariant() ?? "createdat";
        SortDescending = string.Equals(query.SortDir, "desc", StringComparison.OrdinalIgnoreCase);
        Skip = (query.Page - 1) * query.PageSize;
        Take = query.PageSize;
    }
}
