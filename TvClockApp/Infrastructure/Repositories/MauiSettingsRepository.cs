using TvClockApp.Domain.Entities;
using TvClockApp.Domain.Interfaces;

namespace TvClockApp.Infrastructure.Repositories;

public sealed class MauiSettingsRepository : ISettingsRepository
{
    private const string KeyTimeZoneId = "settings.location.timezone_id";
    private const string KeyCityName = "settings.location.city_name";
    private const string KeyGmtOffset = "settings.location.gmt_offset";
    private const string KeyBgColor = "settings.background.color_hex";

    public LocationSetting? GetSelectedLocation()
    {
        var timeZoneId = Preferences.Default.Get(KeyTimeZoneId, string.Empty);
        if (string.IsNullOrWhiteSpace(timeZoneId))
            return null;

        return new LocationSetting
        {
            TimeZoneId = timeZoneId,
            CityName = Preferences.Default.Get(KeyCityName, string.Empty),
            GmtOffset = Preferences.Default.Get(KeyGmtOffset, string.Empty),
        };
    }

    public void SaveSelectedLocation(LocationSetting location)
    {
        ArgumentNullException.ThrowIfNull(location);

        Preferences.Default.Set(KeyTimeZoneId, location.TimeZoneId);
        Preferences.Default.Set(KeyCityName, location.CityName);
        Preferences.Default.Set(KeyGmtOffset, location.GmtOffset);
    }

    public string? GetBackgroundColorHex()
    {
        var hex = Preferences.Default.Get(KeyBgColor, string.Empty);
        return string.IsNullOrWhiteSpace(hex) ? null : hex;
    }

    public void SaveBackgroundColorHex(string hex)
    {
        ArgumentNullException.ThrowIfNull(hex);
        Preferences.Default.Set(KeyBgColor, hex);
    }
}