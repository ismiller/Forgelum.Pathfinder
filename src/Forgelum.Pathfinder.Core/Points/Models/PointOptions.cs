using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core.Points.Models;

/// <inheritdoc />
public class PointOptions : IPointOptions 
{
    /// <inheritdoc />
    public bool IsStrartupPoint { get; set; }
    
    /// <inheritdoc />
    public ContextKey RequiredContextKey { get; set; }
    
    /// <inheritdoc />
    public IFrameOptions? FrameOptions { get; set; }

    /// <inheritdoc />
    public bool IsRequiredSpecifiedContext => true;
    
    /// <inheritdoc />
    public bool IsRequiredRootContext { get; set; }
}