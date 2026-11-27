using TvClockApp.Domain.Entities;

namespace TvClockApp.Application.Services;

public static class LocationCatalog
{
    public static IReadOnlyList<LocationSetting> All { get; } = new List<LocationSetting>
    {
        new() { TimeZoneId = "Asia/Tehran",          CityName = "Tehran",      GmtOffset = "GMT+3:30" },
        new() { TimeZoneId = "America/Toronto",      CityName = "Toronto",     GmtOffset = "GMT-5:00" },
        new() { TimeZoneId = "America/Vancouver",    CityName = "Vancouver",   GmtOffset = "GMT-8:00" },
        new() { TimeZoneId = "America/Chicago",      CityName = "Chicago",     GmtOffset = "GMT-6:00" },
        new() { TimeZoneId = "America/Los_Angeles",  CityName = "Los Angeles", GmtOffset = "GMT-8:00" },
        new() { TimeZoneId = "America/New_York",     CityName = "New York",    GmtOffset = "GMT-5:00" },
        new() { TimeZoneId = "Europe/London",        CityName = "London",      GmtOffset = "GMT+0:00" },
        new() { TimeZoneId = "Europe/Paris",         CityName = "Paris",       GmtOffset = "GMT+1:00" },
        new() { TimeZoneId = "Europe/Madrid",        CityName = "Madrid",      GmtOffset = "GMT+1:00" },
        new() { TimeZoneId = "Europe/Lisbon",        CityName = "Lisbon",      GmtOffset = "GMT+0:00" },
    };

    public static LocationSetting Default => All[0]; // Tehran
}