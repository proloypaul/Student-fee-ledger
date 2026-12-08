namespace StudentFeeLedger.Application.Common.Interfaces;

public sealed class CacheOptions
{
    public TimeSpan DefaultTtl { get; init; } = TimeSpan.FromMinutes(10);
}
