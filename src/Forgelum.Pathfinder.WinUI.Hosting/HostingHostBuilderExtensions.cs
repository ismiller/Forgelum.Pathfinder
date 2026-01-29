using Forgelum.Pathfinder.Core;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Extensions;
using Forgelum.Pathfinder.WinUI.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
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

    public static IHostBuilder ConfigureRoutes(this IHostBuilder hostBuilder, Action<IPointMapBuilder> endpointBuilder)
    {
        Action<IPointMapBuilder> endpointBuilder2 = endpointBuilder;

        hostBuilder.ConfigureServices((context, services) =>
        {
            services
                .AddContextServices()
                .AddEndpoints(endpointBuilder2)
                .AddNavigationManager();
        });

        return hostBuilder;
    }

    public static IHostBuilder ConfigureWindow(this IHostBuilder hostBuilder, Action<WindowOptions> configurator)
    {
        return hostBuilder.ConfigureServices((context, services) =>
        {
            services.AddOptions().Configure(configurator);

            services.AddSingleton<ILazy<IWindow>>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<WindowOptions>>();

                return new LazyWrapper<IWindow>(() => new PathfinderWindow(options));
            });
        });

    }
}
