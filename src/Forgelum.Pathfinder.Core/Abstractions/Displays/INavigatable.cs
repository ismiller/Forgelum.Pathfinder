using Forgelum.Pathfinder.Core.Abstractions.Components;

namespace Forgelum.Pathfinder.Core.Abstractions.Displays;

public interface INavigatable
{
    void Prepare(INavigationArgs args);

    void SetObserver(IViewObserver observer);
}