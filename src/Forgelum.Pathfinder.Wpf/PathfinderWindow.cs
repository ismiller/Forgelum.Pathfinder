using System.Windows;

using Forgelum.Pathfinder.Core;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.Wpf.Components;
using Forgelum.Pathfinder.Wpf.Options;

using Microsoft.Extensions.Options;

namespace Forgelum.Pathfinder.Wpf;

public class PathfinderWindow : IWindow
{
    private readonly Window _instance;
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
        throw new NotImplementedException();
    }

    public INavigationFrame GetRootFrame() => (INavigationFrame)_instance.Content!;

    private Window Instance(WindowOptions options)
    {
        PathfinderFrame frame = new()
        {
            ContextKey = new Key()
        };

        Window window = new()
        {
            Title = options.Title,
            Width = options.Width,
            Height = options.Height,
            MinHeight = options.MinHeight,
            MinWidth = options.MinWidth,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            AllowsTransparency = options.Transparent,
            Left = 100,
            Top = 100,
            Content = frame
        };

        if (options.ExtendsContentIntoTitleBar)
            window.WindowStyle = WindowStyle.None;

        if (options.DisableResize)
            window.ResizeMode = ResizeMode.NoResize;

        window.Activated += Window_Activated;
        window.Closed += Window_Closed;

        return window;
    }

    public void Show() => _instance.Show();
    public void Close() => _instance.Close();

    private void Window_Activated(object? sender, EventArgs e) => 
        Activated?.Invoke(sender, new WindowEventArgs(_scope));

    private void Window_Closed(object? sender, EventArgs e) => 
        Closed?.Invoke(sender, new WindowEventArgs(_scope));
}


