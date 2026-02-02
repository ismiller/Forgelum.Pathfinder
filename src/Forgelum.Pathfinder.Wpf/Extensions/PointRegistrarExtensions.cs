using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.Wpf.Builders;
using Forgelum.Pathfinder.Wpf.Options;

namespace Forgelum.Pathfinder.Wpf.Extensions;

public static class PointRegistrarExtensions
{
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
