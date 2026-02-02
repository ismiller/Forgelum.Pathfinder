namespace Forgelum.Pathfinder.Core.Abstractions;

public interface IWindowBinder
{
    IPointMapBuilder InWindow(IWindowRegistrar registrar);
}