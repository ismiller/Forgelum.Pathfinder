using Forgelum.Pathfinder.Core.Abstractions.Components;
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

    public PathfinderWindow(IOptions<WindowOptions> options)
    {
        _options = options.Value;
        _instance = Instance(_options);
    }

    public void Attach<T>(T attachElement)
    {
        nint hwnd = WindowNative.GetWindowHandle(_instance);
        InitializeWithWindow.Initialize(attachElement, hwnd);
    }

    public INavigationFrame GetRootFrame() => (_instance.Content as INavigationFrame)!;

    private static AppWindow.Window Instance(WindowOptions options)
    {
        var xamlWindow = new AppWindow.Window();
        xamlWindow.AppWindow.MoveAndResize(new Windows.Graphics.RectInt32(100, 100, options.Width, options.Height));
        xamlWindow.ExtendsContentIntoTitleBar = options.ExtendsContentIntoTitleBar;

        xamlWindow.Title = options.Title;

        var rootFrame = new PathfinderFrame();

        xamlWindow.Content = rootFrame;
        xamlWindow.Activate();

        return xamlWindow;
    }
}
