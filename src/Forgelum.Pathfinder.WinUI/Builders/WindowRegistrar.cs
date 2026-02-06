using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.WinUI.Options;

using Microsoft.Extensions.DependencyInjection;

namespace Forgelum.Pathfinder.WinUI.Builders;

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
            o.ExtendsContentIntoTitleBar = _options.ExtendsContentIntoTitleBar;
        });

        return parameter;
    }

}
