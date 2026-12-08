using StudentFeeLedger.Application.Modules.Students.DTOs;
using StudentFeeLedger.Application.Modules.Students.Interfaces;

namespace StudentFeeLedger.Application.Modules.Students.Services;

public sealed class StudentLedgerService : IStudentLedgerService
{
    private readonly IStudentLedgerRepository _repository;

    public StudentLedgerService(IStudentLedgerRepository repository)
    {
        _repository = repository;
    }

    public Task<PagedResult<StudentListItemDto>> GetStudentsAsync(
        StudentListQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 10 : query.PageSize;
        var normalized = query with { Page = page, PageSize = pageSize };
        return _repository.GetStudentsAsync(normalized, cancellationToken);
    }

    public async Task<StudentDetailsDto> GetStudentDetailsAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetStudentDetailsAsync(studentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Student '{studentId}' was not found.");
    }
}
