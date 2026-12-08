using Microsoft.Extensions.DependencyInjection;
using StudentFeeLedger.Application.Modules.Payments.Interfaces;
using StudentFeeLedger.Application.Modules.Payments.Services;

namespace StudentFeeLedger.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IFinancialCalculationService, FinancialCalculationService>();
        return services;
    }
}
