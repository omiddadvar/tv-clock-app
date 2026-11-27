using TvClockApp.Domain.Entities;

namespace TvClockApp.Application.Services;

public sealed class ClockService
{
    private readonly Func<DateTimeOffset> _nowProvider;

    public ClockService(Func<DateTimeOffset>? nowProvider = null)
    {
        _nowProvider = nowProvider ?? (() => DateTimeOffset.Now);
    }

    public DateTime GetNowIn(LocationSetting? location)
    {
        var utcNow = _nowProvider().UtcDateTime;
        var tz = location?.ResolveTimeZone();
        return tz is null ? utcNow.ToLocalTime() : TimeZoneInfo.ConvertTimeFromUtc(utcNow, tz);
    }

    public string GetFormattedTime(LocationSetting? location)
        => GetNowIn(location).ToString("HH:mm:ss");

    public string GetFormattedDate(LocationSetting? location)
        => GetNowIn(location).ToString("dddd, dd MMMM yyyy");
}