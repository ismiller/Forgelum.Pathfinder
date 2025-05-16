using System;

namespace Forgelum.Pathfinder.Core.Abstractions.Displays;

public interface INavigationMessage
{
    Action? NavigationDone { get; }

    object? NavigationData { get; }
}
