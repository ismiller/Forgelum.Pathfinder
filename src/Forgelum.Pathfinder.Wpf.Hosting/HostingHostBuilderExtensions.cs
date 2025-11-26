using Forgelum.Pathfinder.Core;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Extensions;
using Forgelum.Pathfinder.Wpf.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System;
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
