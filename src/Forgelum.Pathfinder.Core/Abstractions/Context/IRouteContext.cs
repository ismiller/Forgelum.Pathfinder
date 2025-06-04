using Forgelum.Pathfinder.Core.Abstractions.Points;

namespace Forgelum.Pathfinder.Core.Abstractions.Context;

public interface IRouteContext
{
    bool IsActive { get; }

    IMoveToPointResult MoveToEndpoint(IPointExecuteRequest request);
}