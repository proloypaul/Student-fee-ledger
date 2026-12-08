using Microsoft.EntityFrameworkCore;

namespace StudentFeeLedger.Infrastructure.Persistence;

public static class ExecutionStrategyExtensions
{
    public static Task ExecuteInTransactionAsync(
        this ApplicationDbContext dbContext,
        Func<CancellationToken, Task> operation,
        CancellationToken cancellationToken = default)
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();
        return strategy.ExecuteAsync(
            async ct =>
            {
                dbContext.ChangeTracker.Clear();
                await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);
                await operation(ct);
                await transaction.CommitAsync(ct);
            },
            cancellationToken);
    }

    public static Task<TResult> ExecuteInTransactionAsync<TResult>(
        this ApplicationDbContext dbContext,
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();
        return strategy.ExecuteAsync(
            async ct =>
            {
                dbContext.ChangeTracker.Clear();
                await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);
                var result = await operation(ct);
                await transaction.CommitAsync(ct);
                return result;
            },
            cancellationToken);
    }
}
