using Microsoft.Extensions.DependencyInjection;

namespace StudentFeeLedger.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register application services, validators, and module handlers here in upcoming phases.
        return services;
    }
}
