using Forgelum.Pathfinder.Core.Abstractions;

namespace Forgelum.Pathfinder.Core;

/// <inheritdoc />
internal class NavigationArgs : INavigationArgs
{
    /// <inheritdoc />
    public INavigationMessage? Message { get; }

    public NavigationArgs(INavigationMessage? message)
    {
        Message = message;
    }
}