namespace TvClockApp.Domain.Entities;

public sealed class LocationSetting
{
    public string TimeZoneId { get; init; } = string.Empty;
    public string CityName { get; init; } = string.Empty;
    public string GmtOffset { get; init; } = string.Empty;
    public string DisplayName => $"{CityName} {GmtOffset}".Trim();

    public TimeZoneInfo? ResolveTimeZone()
    {
        if (string.IsNullOrWhiteSpace(TimeZoneId))
            return null;

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            return null;
        }
        catch (InvalidTimeZoneException)
        {
            return null;
        }
    }
}