using Microsoft.Extensions.DependencyInjection;
using StudentFeeLedger.Application.Modules.Admin.Interfaces;
using StudentFeeLedger.Application.Modules.Admin.Services;
using StudentFeeLedger.Application.Modules.Admission.Interfaces;
using StudentFeeLedger.Application.Modules.Admission.Services;
using StudentFeeLedger.Application.Modules.Payments.Interfaces;
using StudentFeeLedger.Application.Modules.Payments.Services;
using StudentFeeLedger.Application.Modules.Reports.Interfaces;
using StudentFeeLedger.Application.Modules.Reports.Services;
using StudentFeeLedger.Application.Modules.Students.Interfaces;
using StudentFeeLedger.Application.Modules.Students.Services;

namespace StudentFeeLedger.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IFinancialCalculationService, FinancialCalculationService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IAdmissionService, AdmissionService>();
        services.AddScoped<IStudentLedgerService, StudentLedgerService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IReportsService, ReportsService>();
        return services;
    }
}
