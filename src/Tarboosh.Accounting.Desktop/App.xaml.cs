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

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("Efa12025")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:Efa12025 is missing from appsettings.json next to the app.");

        var services = new ServiceCollection();
        services.AddTarbooshData(connectionString);
        Services = services.BuildServiceProvider();
    }
}
