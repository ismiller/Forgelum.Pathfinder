using Forgelum.Pathfinder.Core.Abstractions.Points;

namespace Forgelum.Pathfinder.Core.Abstractions.Context;

public interface IRouteContext
{
    IMoveToPointResult MoveToEndpoint(IPointExecuteRequest request);
}