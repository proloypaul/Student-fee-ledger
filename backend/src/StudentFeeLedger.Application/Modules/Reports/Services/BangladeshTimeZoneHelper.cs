namespace StudentFeeLedger.Application.Modules.Reports.Services;

public static class BangladeshTimeZoneHelper
{
    private static readonly TimeSpan DhakaOffset = TimeSpan.FromHours(6);

    public static (DateTimeOffset StartUtc, DateTimeOffset EndUtc) GetUtcRangeForDhakaDate(DateOnly date)
    {
        var startLocal = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), DhakaOffset);
        var endLocal = startLocal.AddDays(1);
        return (startLocal.ToUniversalTime(), endLocal.ToUniversalTime());
    }

    public static DateOnly GetCurrentDhakaDate()
    {
        var dhakaNow = DateTimeOffset.UtcNow.ToOffset(DhakaOffset);
        return DateOnly.FromDateTime(dhakaNow.Date);
    }
}
