using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using Forgelum.Pathfinder.Core;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.Core.Points.Models;
using Forgelum.Pathfinder.WinUI.Options;

using Microsoft.Extensions.Options;

namespace Forgelum.Pathfinder.WinUI;

public class WindowProvider : IWindowProvider
{
    private readonly IOptionsMonitor<WindowOptions> _options;
    private readonly IOptionsMonitor<InstanceWindowOptions> _instanceOptions;

    private readonly Dictionary<Key, List<PathfinderWindow>> _instances;
    private PathfinderWindow? _primary;

    private readonly SemaphoreSlim _semaphore;

    public WindowProvider(IOptionsMonitor<WindowOptions> options, IOptionsMonitor<InstanceWindowOptions> instanceOptions)
    {
        _options = options;
        _instanceOptions = instanceOptions;

        _instances = [];

        _semaphore = new SemaphoreSlim(1);
    }


    public IWindow GetWindow(Key scopeKey)
    {
        _semaphore.Wait();

        InstanceWindowOptions instanceOptions = _instanceOptions.Get(scopeKey);

        try
        {
            if (instanceOptions.Primary)
            {
                if (_primary is not null) return _primary;
                else
                {
                    return _primary = CreateWindow(scopeKey);
                }
            }

            if (_instances.TryGetValue(scopeKey, out List<PathfinderWindow>? windows))
            {
                if (windows.Count > 0 && instanceOptions.UniqueInstance)
                    return windows[0];

                PathfinderWindow newWindow = CreateWindow(scopeKey);

                windows.Add(newWindow);

                return newWindow;
            }
            else
            {
                PathfinderWindow newWindow = CreateWindow(scopeKey);

                _instances.Add(scopeKey, [newWindow]);

                return newWindow;
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private void Window_Closed(object? sender, WindowEventArgs e) => RemoveWindow(e.Scope);

    private void RemoveWindow(Key scopeKey)
    {
        _semaphore.Wait();

        try
        {
            Key kindKey = scopeKey.Value.Split("::")[0];
            InstanceWindowOptions instanceOptions = _instanceOptions.Get(kindKey);

            if (instanceOptions.Primary && _primary is not null)
            {
                foreach (List<PathfinderWindow> instances in _instances.Values)
                    foreach (PathfinderWindow window in instances)
                    {
                        window.Closed -= Window_Closed;
                        window.Close();
                    }

                _instances.Clear();

                _primary.Closed -= Window_Closed;
                _primary = null;
            }

            if (_instances.TryGetValue(kindKey, out List<PathfinderWindow>? windows))
            {
                PathfinderWindow? requiredWindow = windows.FirstOrDefault(w => w.Scope == scopeKey);
                if (requiredWindow is null) return;

                requiredWindow.Closed -= Window_Closed;
                windows.Remove(requiredWindow);
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private PathfinderWindow CreateWindow(Key scopeKey)
    {
        InstanceWindowOptions instanceOptions = _instanceOptions.Get(scopeKey);

        Key windowKey = scopeKey;

        if (_instances.TryGetValue(scopeKey, out List<PathfinderWindow>? windows))
        {
            if (instanceOptions.UniqueInstance)
                windowKey = string.Format("{0}::{1}", scopeKey, windows.Count);
        }

        PathfinderWindow newWindow = new(_options.Get(scopeKey), windowKey);
        newWindow.Closed += Window_Closed;

        return newWindow;
    }
}