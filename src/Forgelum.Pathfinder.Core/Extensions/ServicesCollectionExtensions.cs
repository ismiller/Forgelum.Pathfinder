using Forgelum.Pathfinder.Core.Abstractions.Context;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.Core.Points.Builders;
using Forgelum.Pathfinder.Core.Points;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace Forgelum.Pathfinder.Core.Extensions;

public static class ServicesCollectionExtensions
{
    public static IServiceCollection AddNavigationManager(this IServiceCollection services)
    {
        return services.AddSingleton<INavigationManager, NavigationManager>();
    }

    public static IServiceCollection AddContextServices(this IServiceCollection services)
    {
        return services.AddSingleton<IRouteContextResolver, RouteContextResolver>()
            .AddSingleton<IContextProvider, ContextProvider>();
    }

    public static IServiceCollection AddEndpoints(this IServiceCollection services, Action<IWindowBinder> endpointBuilder)
    {
        return services
            .RegisterEndpoints(endpointBuilder)
            .AddSingleton<IPointProvider, PointProvider>();
    }

    private static IServiceCollection RegisterEndpoints(this IServiceCollection services, Action<IWindowBinder> endpointBuilder)
    {
        IWindowBinder binder = new WindowBinder();
        endpointBuilder.Invoke(binder);

        foreach(IPointMap map in (binder as IBuild<IServiceCollection, IEnumerable<IPointMap>>)!.Build(services))
            services.AddSingleton(map);

        return services;
    }
}
