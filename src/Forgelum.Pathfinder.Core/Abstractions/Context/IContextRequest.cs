namespace Forgelum.Pathfinder.Core.Abstractions.Context;

public interface IContextRequest
{
    string ContextKey { get; }

    bool IsRequiredSpecifiedContext { get; }

    bool IsRequiredRootContext { get; }
}