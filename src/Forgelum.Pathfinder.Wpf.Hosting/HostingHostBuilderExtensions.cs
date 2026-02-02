using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Extensions;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using System.Windows;

namespace Forgelum.Pathfinder.Wpf.Hosting;

public static class HostingHostBuilderExtensions
{
    public static IHostBuilder UseWpfApp<TApplication>(this IHostBuilder hostBuilder)
        where TApplication : Application, new()
    {
        return hostBuilder.ConfigureServices((context, services) =>
        {
            services.AddHostedService<WpfHostedService<TApplication>>();
        });
    }

    public static IHostBuilder ConfigureRoutes(this IHostBuilder hostBuilder, Action<IWindowBinder> endpointBuilder)
    {
        Action<IWindowBinder> endpointBuilder2 = endpointBuilder;

        hostBuilder.ConfigureServices((context, services) =>
        {
            services
                .AddContextServices()
                .AddEndpoints(endpointBuilder2)
                .AddSingleton<IWindowProvider, WindowProvider>()
                .AddNavigationManager();
        });

        return hostBuilder;
    }
}
