using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Wpf.Components;
using Forgelum.Pathfinder.Wpf.Options;
using Microsoft.Extensions.Options;
using System.Windows;

namespace Forgelum.Pathfinder.Wpf;

public class PathfinderWindow : IWindow
{
    private readonly Window _instance;
    private readonly WindowOptions _options;

    public PathfinderWindow(IOptions<WindowOptions> options)
    {
        _options = options.Value;
        _instance = Instance(_options);
    }

    public void Attach<T>(T attachElement)
    {
        throw new NotImplementedException();
    }

    public INavigationFrame GetRootFrame() => (INavigationFrame)_instance.Content!;

    private static Window Instance(WindowOptions options)
    {
        PathfinderFrame frame = new();

        Window window = new()
        {
            Title = options.Title,
            Width = options.Width,
            Height = options.Height,
            MinHeight = options.MinHeight,
            MinWidth = options.MinWidth,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = 100,
            Top = 100,
            Content = frame
        };

        window.Show();

        return window;
    }
}


