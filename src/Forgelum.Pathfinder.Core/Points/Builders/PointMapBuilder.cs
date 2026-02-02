using System;
using System.Collections.Generic;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Forgelum.Pathfinder.Core.Points.Builders;

internal class PointMapBuilder : IPointMapBuilder, IBuild<IServiceCollection, IPointMap>
{
    private readonly List<IPointBinder> _binders;
    private readonly Key _windowKey;

    public PointMapBuilder(Key targetWindow)
    {
        _binders = [];
        _windowKey = targetWindow;
    }

    ///<inheritdoc />
    public IPointMapBuilder AttachSchemeToContext(Key contextKey, Action<IPointBinder> pointBinder)
    {
        ArgumentNullException.ThrowIfNull(pointBinder, nameof(pointBinder));

        IPointBinder binder = new PointBinder(contextKey);
        _binders.Add(binder);

        pointBinder.Invoke(binder);

        return this;
    }

    ///<inheritdoc />
    public IPointMapBuilder AttachSchemeToRoot(Action<IPointBinder> pointBinder)
    {
        ArgumentNullException.ThrowIfNull(pointBinder, nameof(pointBinder));

        IPointBinder binder = new PointBinder();
        _binders.Add(binder);

        pointBinder.Invoke(binder);

        return this;
    }

    ///<inheritdoc />
    public IPointMap Build(IServiceCollection services)
    {
        IPointMap points = new PointMap(_windowKey);

        foreach(IPointBinder binder in _binders)
            if (binder is IBuild<IServiceCollection, IEnumerable<IPoint>> buider)
                foreach (IPoint point in buider.Build(services))
                    points.RegisterPoint(point);

        return points;
    }
}