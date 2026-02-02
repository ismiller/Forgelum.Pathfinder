using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Extensions;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;

using System;

namespace Forgelum.Pathfinder.WinUI.Hosting;

public static class HostingHostBuilderExtensions
{
    public static IHostBuilder UseWinUIApp<TApplication>(this IHostBuilder hostBuilder)
        where TApplication : Application, new()
    {
        return hostBuilder.ConfigureServices((context, services) =>
        {
            services.AddHostedService<WinUIHostedService<TApplication>>();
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
