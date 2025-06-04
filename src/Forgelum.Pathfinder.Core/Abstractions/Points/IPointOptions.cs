using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointOptions
{
    bool IsStrartupPoint { get; }

    public ContextKey RequiredContextKey { get; }

    public IFrameOptions? FrameOptions { get; }

    public bool IsRequiredSpecifiedContext => true;

    public bool IsRequiredRootContext { get; set; }
}