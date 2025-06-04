using System;
using Forgelum.Pathfinder.Core.Abstractions;

namespace Forgelum.Pathfinder.Core;

/// <inheritdoc />
public class Message : INavigationMessage
{
    /// <inheritdoc />
    public Action? NavigationDone { get; init; }

    /// <inheritdoc />
    public object? NavigationData { get; init; }
}