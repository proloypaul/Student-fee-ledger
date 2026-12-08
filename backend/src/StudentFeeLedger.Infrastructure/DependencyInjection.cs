using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using StudentFeeLedger.Application.Common.Interfaces;
using StudentFeeLedger.Application.Modules.Admin.Interfaces;
using StudentFeeLedger.Application.Modules.Admission.Interfaces;
using StudentFeeLedger.Application.Modules.Payments.Interfaces;
using StudentFeeLedger.Application.Modules.Reports.Interfaces;
using StudentFeeLedger.Application.Modules.Students.Interfaces;
using StudentFeeLedger.Infrastructure.Caching;
using StudentFeeLedger.Infrastructure.Modules.Admin.Repositories;
using StudentFeeLedger.Infrastructure.Modules.Admission.Repositories;
using StudentFeeLedger.Infrastructure.Modules.Payments.Repositories;
using StudentFeeLedger.Infrastructure.Modules.Reports.Repositories;
using StudentFeeLedger.Infrastructure.Modules.Students.Repositories;
using StudentFeeLedger.Infrastructure.Persistence;

namespace StudentFeeLedger.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                npgsqlOptions.EnableRetryOnFailure(maxRetryCount: 3);
            }));

        var redisConnectionString = configuration["Redis:ConnectionString"] ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var options = ConfigurationOptions.Parse(redisConnectionString);
            options.AbortOnConnectFail = false;
            options.ConnectRetry = 3;
            options.ReconnectRetryPolicy = new ExponentialRetry(1000);
            return ConnectionMultiplexer.Connect(options);
        });

        var ttlMinutes = int.TryParse(configuration["Redis:DefaultTtlMinutes"], out var parsed) && parsed > 0
            ? parsed
            : 10;
        services.AddSingleton(new CacheOptions { DefaultTtl = TimeSpan.FromMinutes(ttlMinutes) });
        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddScoped<IAdmissionRepository, AdmissionRepository>();
        services.AddScoped<IStudentLedgerRepository, StudentLedgerRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IReportsRepository, ReportsRepository>();

        services.AddHealthChecks()
            .AddNpgSql(connectionString, name: "postgresql", tags: ["ready"])
            .AddRedis(redisConnectionString, name: "redis", tags: ["ready"]);

        return services;
    }
}
