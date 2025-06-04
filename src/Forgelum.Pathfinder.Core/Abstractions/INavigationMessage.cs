using System;

namespace Forgelum.Pathfinder.Core.Abstractions;

public interface INavigationMessage
{
    Action? NavigationDone { get; }

    object? NavigationData { get; }
}
