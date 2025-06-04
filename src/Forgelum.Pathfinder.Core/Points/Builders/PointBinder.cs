using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Components;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;

namespace Forgelum.Pathfinder.Core.Points.Builders;

internal class PointBinder : IPointBinder, IBuild<IServiceCollection, IEnumerable<IPoint>>
{
    private readonly List<IPointRegistrar> _registrars;
    private readonly bool _isExecuteInRoot = false;
    private readonly ContextKey _requiredContextKey;

    public PointBinder(ContextKey contextKey) : this(contextKey, false) { }

    public PointBinder() : this(new(), true) { }

    private PointBinder(ContextKey contextKey, bool isExecuteInRoot)
    {
        _requiredContextKey = contextKey;
        _isExecuteInRoot = isExecuteInRoot;
        _registrars = [];
    }

    public IPointRegistrar AddPoint()
    {
        IPointRegistrar registrar = _isExecuteInRoot 
            ? new PointRegistrar() 
            : new PointRegistrar(_requiredContextKey);

        _registrars.Add(registrar);

        return registrar;
    }

    public IEnumerable<IPoint> Build(IServiceCollection services)
    {
        foreach (IPointRegistrar blank in _registrars)
        {
            if (blank is not IBuild<IServiceCollection, IPoint> blankBuilder)
                continue;

            IPoint point = blankBuilder.Build(services);

            yield return point;
        }
    }
}
