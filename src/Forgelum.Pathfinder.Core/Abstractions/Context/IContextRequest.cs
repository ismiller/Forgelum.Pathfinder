using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core.Abstractions.Context;

public interface IContextRequest
{
    Key ContextKey { get; }

    Key ScopeKey { get; }

    bool IsSpecifiedContext { get; }

    bool IsRootContext { get; }
}