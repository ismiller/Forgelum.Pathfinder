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

    public static IPointMapBuilder InMultipleWindow(this IWindowBinder registrar, Action<WindowOptions> configure) =>
        registrar.InWindow(new(), false, false, configure);

    public static IPointMapBuilder InUniqueWindow(this IWindowBinder registrar, Action<WindowOptions> configure) =>
        registrar.InWindow(new(), false, true, configure);

    public static IPointMapBuilder InPrimaryWindow(this IWindowBinder registrar, Action<WindowOptions> configure) =>
        registrar.InWindow(new(), true, true, configure);

    public static IPointMapBuilder InMultipleWindow(this IWindowBinder registrar, Key windowKey, Action<WindowOptions> configure) =>
        registrar.InWindow(windowKey, false, false, configure);

    public static IPointMapBuilder InUniqueWindow(this IWindowBinder registrar, Key windowKey, Action<WindowOptions> configure) =>
        registrar.InWindow(windowKey, false, true, configure);

    public static IPointMapBuilder InPrimaryWindow(this IWindowBinder registrar, Key windowKey, Action<WindowOptions> configure) =>
        registrar.InWindow(windowKey, true, true, configure);

    public static IPointMapBuilder InWindow(this IWindowBinder registrar, Key windowKey, bool primary, bool unique, Action<WindowOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(registrar, nameof(registrar));
        ArgumentNullException.ThrowIfNull(configure, nameof(configure));

        WindowOptions options = new();
        configure.Invoke(options);

        IWindowRegistrar windowRegistrar = new WindowRegistrar(options, windowKey)
        {
            Primary = primary,
            UniqueInstance = unique
        };

        return registrar.InWindow(windowRegistrar);
    }
}