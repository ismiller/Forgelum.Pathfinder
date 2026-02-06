using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.Wpf.Options;

using Microsoft.Extensions.DependencyInjection;

namespace Forgelum.Pathfinder.Wpf.Builders;

internal class WindowRegistrar : IWindowRegistrar
{
    private readonly WindowOptions _options;

    internal WindowRegistrar(WindowOptions options) : this(options, new Key()) { }

    internal WindowRegistrar(WindowOptions options, Key key)
    {
        _options = options;
        Key = key;
    }

    public Key Key { get; private set; }

    public bool Primary { get; set; }

    public bool UniqueInstance { get; set; }

    public IServiceCollection Build(IServiceCollection parameter)
    {
        parameter.Configure<WindowOptions>(Key.Value, o =>
        {
            o.Width = _options.Width;
            o.Height = _options.Height;
            o.Title = _options.Title;
            o.MinWidth = _options.MinWidth;
            o.MinHeight = _options.MinHeight;
            o.DisableResize = _options.DisableResize;
            o.Transparent = _options.Transparent;
            o.ExtendsContentIntoTitleBar = _options.ExtendsContentIntoTitleBar;
        });

        return parameter;
    }
}
