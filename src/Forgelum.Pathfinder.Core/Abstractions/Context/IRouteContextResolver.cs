using Forgelum.Pathfinder.Core.Abstractions.Components;

namespace Forgelum.Pathfinder.Core.Abstractions.Context;

public interface IRouteContextResolver
{
    IRouteContext Resolve(INavigationFrame frame);
}