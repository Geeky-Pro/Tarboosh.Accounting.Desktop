using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tarboosh.Data.Services;

namespace Tarboosh.Data;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the read-only EFA12025 data layer.
    /// The connection string comes from the host app's configuration
    /// (appsettings.json on the user's machine — never committed with a password).
    /// </summary>
    public static IServiceCollection AddTarbooshData(
        this IServiceCollection services, string connectionString)
    {
        services.AddDbContextFactory<EfaDbContext>(options =>
            options.UseSqlServer(connectionString)
                   .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

        services.AddSingleton<IChartOfAccountsService, ChartOfAccountsService>();
        return services;
    }
}
