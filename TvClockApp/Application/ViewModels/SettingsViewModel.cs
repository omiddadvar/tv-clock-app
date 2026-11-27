using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvClockApp.Application.Services;
using TvClockApp.Domain.Entities;
using TvClockApp.Domain.Interfaces;

namespace TvClockApp.Application.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsRepository _settingsRepository;

    public SettingsViewModel(ISettingsRepository settingsRepository)
    {
        _settingsRepository = settingsRepository;
    }

    public IReadOnlyList<LocationSetting> AvailableLocations => LocationCatalog.All;

    [ObservableProperty]
    private LocationSetting? _selectedLocation;

    [ObservableProperty]
    private string _selectedBackgroundHex = "#1A1B2E"; // default deep-blue glass base

    public IReadOnlyList<string> AvailableColors { get; } = new[]
    {
        "#1A1B2E", // deep blue
        "#2D1B3D", // deep purple
        "#1B2E1B", // deep green
        "#2E1B1B", // deep maroon
        "#222222", // charcoal
    };

    public void Load()
    {
        SelectedLocation = _settingsRepository.GetSelectedLocation() ?? LocationCatalog.Default;
        SelectedBackgroundHex = _settingsRepository.GetBackgroundColorHex() ?? "#1A1B2E";
    }

    [RelayCommand]
    private void SelectColor(string hex) => SelectedBackgroundHex = hex;

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (SelectedLocation is not null)
            _settingsRepository.SaveSelectedLocation(SelectedLocation);

        _settingsRepository.SaveBackgroundColorHex(SelectedBackgroundHex);

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task CancelAsync() => await Shell.Current.GoToAsync("..");
}