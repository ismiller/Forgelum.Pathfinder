using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointOptions
{
    bool IsStartupPoint { get; }

    public Key RequiredContextKey { get; }

    public IFrameOptions? FrameOptions { get; }

    public bool IsRequiredSpecifiedContext => true;

    public bool IsRequiredRootContext { get; set; }
}