using TvClockApp.Presentation.Pages;

namespace TvClockApp.Presentation;

internal static class ServiceRegisteration
{
    public static void AddPresentationServices(this IServiceCollection services)
    {
        services.AddTransient<HomePage>();
        services.AddTransient<SettingsPage>();
    }
}
