using Forgelum.Pathfinder.Core.Abstractions.Components;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointOptions
{
    bool IsRootPoint { get; }

    public string? RequiredContextKey { get; }

    public IFrameOptions? FrameOptions { get; }

    public bool IsRequiredSpecifiedContext { get; }

    public bool IsRequiredRootContext { get; set; }
}