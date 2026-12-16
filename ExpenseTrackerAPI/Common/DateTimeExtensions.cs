namespace ExpenseTrackerAPI.Common;

public static class DateTimeExtensions
{
    /// <summary>Treats an unspecified kind as UTC, converts local times to UTC.</summary>
    public static DateTime AsUtc(this DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc),
    };
}
