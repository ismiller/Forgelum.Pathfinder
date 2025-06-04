using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core.Abstractions.Context;

public interface IContextRequest
{
    ContextKey RequiredContextKey { get; }

    bool IsRequiredSpecifiedContext { get; }

    bool IsRequiredRootContext { get; }
}