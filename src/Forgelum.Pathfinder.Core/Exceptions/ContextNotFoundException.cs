using System;

namespace Forgelum.Pathfinder.Core.Exceptions;

public class ContextNotFoundException : Exception
{
    public string ContextKey { get; } = string.Empty;

    public ContextNotFoundException() : base() { }

    public ContextNotFoundException(string message) : base(message) { }

    public ContextNotFoundException(string contextKey, string message) : this(message)
    {
        ContextKey = contextKey;
    }
}
