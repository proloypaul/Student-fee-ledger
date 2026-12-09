namespace StudentFeeLedger.Application.Modules.Reports.DTOs;

public sealed record BranchDueProgramDto(
    Guid ProgramId,
    string ProgramName,
    int StudentCount,
    long TotalDue);

public sealed record BranchDueReportDto(
    Guid BranchId,
    string BranchName,
    int TotalStudents,
    long TotalDue,
    IReadOnlyList<BranchDueProgramDto> Programs);
