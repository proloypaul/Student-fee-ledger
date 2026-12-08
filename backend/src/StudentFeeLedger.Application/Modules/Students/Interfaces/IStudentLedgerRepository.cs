using StudentFeeLedger.Application.Modules.Students.DTOs;

namespace StudentFeeLedger.Application.Modules.Students.Interfaces;

public interface IStudentLedgerRepository
{
    Task<PagedResult<StudentListItemDto>> GetStudentsAsync(StudentListQuery query, CancellationToken cancellationToken = default);
    Task<StudentDetailsDto?> GetStudentDetailsAsync(Guid studentId, CancellationToken cancellationToken = default);
}
