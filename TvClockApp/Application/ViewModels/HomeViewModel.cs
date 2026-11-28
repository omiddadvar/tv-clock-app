using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvClockApp.Application.Services;
using TvClockApp.Domain.Entities;
using TvClockApp.Domain.Interfaces;
using TvClockApp.Presentation.Pages;

namespace TvClockApp.Application.ViewModels;

public sealed partial class HomeViewModel : ObservableObject
{
    private readonly ClockService _clockService;
    private readonly ISettingsRepository _settingsRepository;
    private IDispatcherTimer? _timer;
    private LocationSetting? _location;

    public HomeViewModel(ClockService clockService, ISettingsRepository settingsRepository)
    {
        _clockService = clockService;
        _settingsRepository = settingsRepository;
    }


    [ObservableProperty]
    private string _currentTime = "--:--:--";

    [ObservableProperty]
    private string _currentDate = "Loading...";

    [ObservableProperty]
    private string _locationCaption = "Tehran";

    [ObservableProperty]
    private Color _backgroundColor = Color.FromArgb("#1A1B2E");

    // ---- Lifecycle ----

    public void Load()
    {
        _location = _settingsRepository.GetSelectedLocation() ?? LocationCatalog.Default;
        LocationCaption = _location.CityName;

        var hex = _settingsRepository.GetBackgroundColorHex();
        if (!string.IsNullOrWhiteSpace(hex) && Color.TryParse(hex, out var color))
            BackgroundColor = color;

        Tick();
    }

    public void Start() => _timer?.Start();
    public void Stop() => _timer?.Stop();

    public void AttachTimer(IDispatcherTimer timer)
    {
        _timer = timer;
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (_, _) => Tick();
    }

    private void Tick()
    {
        CurrentTime = _clockService.GetFormattedTime(_location);
        CurrentDate = _clockService.GetFormattedDate(_location);
    }


    [RelayCommand]
    private async Task OpenSettingsAsync()
        => await Shell.Current.GoToAsync(nameof(SettingsPage));
}