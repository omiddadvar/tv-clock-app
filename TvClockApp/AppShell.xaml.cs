using TvClockApp.Presentation.Pages;

namespace TvClockApp;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));

        HomeContent.Content = services.GetRequiredService<HomePage>();
    }
}
