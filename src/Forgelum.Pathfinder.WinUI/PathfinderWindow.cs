using System;

using Forgelum.Pathfinder.Core;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.WinUI.Components;
using Forgelum.Pathfinder.WinUI.Options;

using Microsoft.Extensions.Options;

using WinRT.Interop;

using AppWindow = Microsoft.UI.Xaml;

namespace Forgelum.Pathfinder.WinUI;

public class PathfinderWindow : IWindow
{
    private readonly AppWindow.Window _instance;
    private readonly WindowOptions _options;
    private readonly Key _scope;

    public PathfinderWindow(IOptions<WindowOptions> options)
        : this(options.Value, new()) { }

    public PathfinderWindow(WindowOptions options, Key scopeKey)
    {
        _options = options.Value;
        _instance = Instance(_options);
        _scope = scopeKey;
    }

    public event EventHandler<WindowEventArgs>? Activated;
    public event EventHandler<WindowEventArgs>? Closed;

    public Key Scope => _scope;

    public void Attach<T>(T attachElement)
    {
        nint hwnd = WindowNative.GetWindowHandle(_instance);
        InitializeWithWindow.Initialize(attachElement, hwnd);
    }

    public INavigationFrame GetRootFrame() => (_instance.Content as INavigationFrame)!;

    private AppWindow.Window Instance(WindowOptions options)
    {
        var xamlWindow = new AppWindow.Window();
        xamlWindow.AppWindow.MoveAndResize(new Windows.Graphics.RectInt32(100, 100, options.Width, options.Height));
        xamlWindow.ExtendsContentIntoTitleBar = options.ExtendsContentIntoTitleBar;

        xamlWindow.Title = options.Title;

        PathfinderFrame rootFrame = new()
        {
            ContextKey = new Key()
        };

        xamlWindow.Content = rootFrame;

        xamlWindow.Activated += Window_Activated;
        xamlWindow.Closed += Window_Closed;

        return xamlWindow;
    }

    public void Show() => _instance.Activate();
    public void Close() => _instance.Close();

    private void Window_Activated(object sender, AppWindow.WindowActivatedEventArgs args)
        => Activated?.Invoke(sender, new WindowEventArgs(_scope));

    private void Window_Closed(object sender, AppWindow.WindowEventArgs args)
        => Closed?.Invoke(sender, new WindowEventArgs(_scope));
}
