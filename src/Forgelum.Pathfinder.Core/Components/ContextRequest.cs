using Forgelum.Pathfinder.Core.Abstractions.Context;

namespace Forgelum.Pathfinder.Core.Components;

/// <inheritdoc />
public class ContextRequest : IContextRequest
{
    /// <inheritdoc />
    public Key ContextKey { get; set; }

    /// <inheritdoc />
    public Key ScopeKey { get; set; }

    /// <inheritdoc />
    public bool IsSpecifiedContext { get; set; }

    /// <inheritdoc />
    public bool IsRootContext { get; set; }
}