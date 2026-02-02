using System.Collections.Concurrent;
using System.Collections.Generic;

using Forgelum.Pathfinder.Core;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.WinUI.Options;

using Microsoft.Extensions.Options;

namespace Forgelum.Pathfinder.WinUI;

public class WindowProvider : IWindowProvider
{
    private readonly IOptionsMonitor<WindowOptions> _options;

    private readonly ConcurrentDictionary<Key, PathfinderWindow> _windows;

    public WindowProvider(IOptionsMonitor<WindowOptions> options)
    {
        _options = options;
        _windows = [];
    }

    public IWindow GetWindow(Key scopeKey)
    {
        WindowOptions requiredOptions = _options.Get(scopeKey);

        PathfinderWindow window = _windows.GetOrAdd(scopeKey, s =>
        {
            PathfinderWindow window = new(requiredOptions, scopeKey);

            window.Closed += Window_Closed;

            return window;
        });

        return window;
    }

    private void Window_Closed(object? sender, WindowEventArgs e) => RemoveWindow(e.Scope);

    private void RemoveWindow(Key scopeKey)
    {
        if (_windows.Remove(scopeKey, out PathfinderWindow? window) && window is not null)
            window.Closed -= Window_Closed;
    }
}
