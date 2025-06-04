using Forgelum.Pathfinder.Core.Abstractions.Context;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.Core.Points.Builders;
using Forgelum.Pathfinder.Core.Points;
using Microsoft.Extensions.DependencyInjection;
using System;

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

    public static IServiceCollection AddEndpoints(this IServiceCollection services, Action<IPointMapBuilder> endpointBuilder)
    {
        return services
            .AddSingleton(BuildEndpoints(services, endpointBuilder))
            .AddTransient<IPointProvider, PointProvider>();
    }

    private static IPointMap BuildEndpoints(IServiceCollection services, Action<IPointMapBuilder> endpointBuilder)
    {
        IPointMapBuilder currentEndpointBuilder = new PointMapBuilder();
        endpointBuilder.Invoke(currentEndpointBuilder);

        return (currentEndpointBuilder as IBuild<IServiceCollection, IPointMap>)!.Build(services);
    }
}
