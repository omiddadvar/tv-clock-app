using TvClockApp.Domain.Entities;

namespace TvClockApp.Domain.Interfaces;

public interface ISettingsRepository
{
    LocationSetting? GetSelectedLocation();
    void SaveSelectedLocation(LocationSetting location);
    string? GetBackgroundColorHex();
    void SaveBackgroundColorHex(string hex);
}