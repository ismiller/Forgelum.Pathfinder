using Forgelum.Pathfinder.Core.Abstractions.Displays;
using System;

namespace Forgelum.Pathfinder.Core.Abstractions.Components;

public interface INavigationFrame
{
    string ContextKey { get; set; }

    event EventHandler? FrameUnloaded;

    IMoveToPointResult ExecuteNavigation(Type viewType, IViewModelContainer container, IFrameOptions options);

    INavigationFrame? FindNestedFrame(string contextKey);
}