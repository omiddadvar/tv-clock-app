using TvClockApp.Domain.Interfaces;
using TvClockApp.Infrastructure.Repositories;

namespace TvClockApp.Infrastructure;

internal static class ServiceRegisteration
{
    public static void AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddSingleton<ISettingsRepository, MauiSettingsRepository>();
    }
}
