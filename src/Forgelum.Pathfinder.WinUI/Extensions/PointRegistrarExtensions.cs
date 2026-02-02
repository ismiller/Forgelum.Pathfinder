using System;

using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.WinUI.Builders;
using Forgelum.Pathfinder.WinUI.Components;
using Forgelum.Pathfinder.WinUI.Options;

using Microsoft.UI.Xaml.Media.Animation;

namespace Forgelum.Pathfinder.WinUI.Extensions;

public static class PointRegistrarExtensions
{
    public static IPointRegistrar AddSlideTransitionInfo(this IPointRegistrar blank) 
    {
        return blank.SetFrameOptions(
            FrameOptions.Create<SlideNavigationTransitionInfo>());
    }

    public static IPointMapBuilder InWindow(this IWindowBinder registrar, Action<WindowOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(registrar, nameof(registrar));
        ArgumentNullException.ThrowIfNull(configure, nameof(configure));

        WindowOptions options = new();
        configure.Invoke(options);

        IWindowRegistrar windowRegistrar = new WindowRegistrar(options);

        return registrar.InWindow(windowRegistrar);
    }

    public static IPointMapBuilder InWindow(this IWindowBinder registrar, Key windowKey, Action<WindowOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(registrar, nameof(registrar));
        ArgumentNullException.ThrowIfNull(configure, nameof(configure));

        WindowOptions options = new();
        configure.Invoke(options);

        IWindowRegistrar windowRegistrar = new WindowRegistrar(options, windowKey);

        return registrar.InWindow(windowRegistrar);
    }
}