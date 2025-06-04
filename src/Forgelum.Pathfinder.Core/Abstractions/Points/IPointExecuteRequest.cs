using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Displays;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointExecuteRequest
{
    IPoint DestinationPoint { get; }

    IViewModelContainer ViewModelContainer { get; }

    IFrameOptions Options { get; }

    INavigationMessage? Message { get; }
}