using StudentFeeLedger.Application.Modules.Admission.DTOs;

namespace StudentFeeLedger.Application.Modules.Admission.Interfaces;

public interface IAdmissionService
{
    Task<AdmitStudentResponse> AdmitStudentAsync(AdmitStudentRequest request, CancellationToken cancellationToken = default);
}
