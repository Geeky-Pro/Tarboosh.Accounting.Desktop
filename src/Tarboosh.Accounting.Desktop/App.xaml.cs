using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tarboosh.Data;

namespace Tarboosh.Accounting.Desktop;

public partial class App : Application
{
    /// <summary>Application-wide services (data layer today, more later).</summary>
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // appsettings.json is the tracked template (placeholder password only).
        // The real connection string lives in appsettings.local.json, which is
        // git-ignored, so a password can never be committed by accident.
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.local.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("Efa12025")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:Efa12025 is missing from appsettings.local.json next to the app.");

        var services = new ServiceCollection();
        services.AddTarbooshData(connectionString);
        Services = services.BuildServiceProvider();
    }
}
