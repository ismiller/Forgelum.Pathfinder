using Forgelum.Pathfinder.Core.Points.Models;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointProvider
{
    PointScope? GetPoint(IPointRequest request);
    PointScope GetStartupPoint();
}