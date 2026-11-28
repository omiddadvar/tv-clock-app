using TvClockApp.Application.Services;
using TvClockApp.Domain.Entities;
using TvClockApp.Domain.Interfaces;

namespace TvClockApp.Infrastructure.Repositories;

public sealed class MauiSettingsRepository : ISettingsRepository
{
    private const string SelectedLocationKey = "settings.selected_location_name";
    private const string BackgroundColorKey = "settings.background_color_hex";
    private const string DefaultBackgroundHex = "#1A1B2E";

    public LocationSetting? GetSelectedLocation()
    {
        var name = Preferences.Default.Get(SelectedLocationKey, string.Empty);
        if (string.IsNullOrWhiteSpace(name))
            return null;

        return LocationCatalog.All.FirstOrDefault(l => l.DisplayName == name);
    }

    public void SaveSelectedLocation(LocationSetting location)
        => Preferences.Default.Set(SelectedLocationKey, location.DisplayName);

    public string? GetBackgroundColorHex()
    {
        var hex = Preferences.Default.Get(BackgroundColorKey, string.Empty);
        return string.IsNullOrWhiteSpace(hex) ? null : hex;
    }

    public void SaveBackgroundColorHex(string hex)
        => Preferences.Default.Set(BackgroundColorKey, hex ?? DefaultBackgroundHex);
}