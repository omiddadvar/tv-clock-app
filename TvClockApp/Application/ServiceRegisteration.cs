using TvClockApp.Application.Services;
using TvClockApp.Application.ViewModels;

namespace TvClockApp.Application;

internal static class ServiceRegisteration
{
    public static void AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<ClockService>();
        services.AddSingleton<HomeViewModel>();
        services.AddTransient<SettingsViewModel>();
    }
}
