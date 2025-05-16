namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointProvider
{
    IPoint? GetPoint(IPointRequest request);
}