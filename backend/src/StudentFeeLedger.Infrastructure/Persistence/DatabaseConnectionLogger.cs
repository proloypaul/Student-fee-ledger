using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace StudentFeeLedger.Infrastructure.Persistence;

public static class DatabaseConnectionLogger
{
    public static async Task LogDatabaseConnectionsAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseConnection");

        // PostgreSQL connection check
        try
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);

            if (canConnect)
            {
                logger.LogInformation("PostgreSQL database connection successful.");
            }
            else
            {
                logger.LogError("PostgreSQL database connection failed.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unable to connect to PostgreSQL database.");
        }

        // Redis connection check
        try
        {
            var redis = scope.ServiceProvider.GetRequiredService<IConnectionMultiplexer>();

            if (redis.IsConnected)
            {
                logger.LogInformation("Redis connection successful.");
            }
            else
            {
                logger.LogError("Redis connection failed.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unable to connect to Redis.");
        }
    }
}
