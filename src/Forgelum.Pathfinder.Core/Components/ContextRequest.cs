using Forgelum.Pathfinder.Core.Abstractions.Context;

namespace Forgelum.Pathfinder.Core.Components;

/// <inheritdoc />
public class ContextRequest : IContextRequest
{
    /// <inheritdoc />
    public ContextKey RequiredContextKey { get; set; }

    /// <inheritdoc />
    public bool IsRequiredSpecifiedContext { get; set; }

    /// <inheritdoc />
    public bool IsRequiredRootContext { get; set; }
}