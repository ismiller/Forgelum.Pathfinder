using System;
using System.Collections.Generic;

using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.Core.Points.Models;

namespace Forgelum.Pathfinder.Core.Points;

/// <inheritdoc />
internal class PointProvider : IPointProvider
{
    private Dictionary<string, PointScope> _points;
    private PointScope _startupPoint;
    public PointProvider(IEnumerable<IPointMap> endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints, nameof(endpoints));

        _points = [];

        foreach (IPointMap map in endpoints)
            foreach (IPoint point in map)
            {
                PointScope pointScope = RegisterPoint(point, map.ScopeKey);

                if (point.Options.IsStartupPoint)
                {
                    if (_startupPoint is not null) 
                        throw new InvalidOperationException("Установлено более одно стартовой точки.");

                    _startupPoint = pointScope;
                }

            }

        if (_startupPoint is null)
            throw new InvalidOperationException("Не установлено ни одной стартовой точки.");
    }

    /// <inheritdoc />
    public PointScope? GetPoint(IPointRequest request)
    {
        string key = request.RequiredViewModelType.FullName!;
        if (!string.IsNullOrEmpty(request.ViewModelKey))
            key = string.Format("{0}.{1}", key, request.ViewModelKey);

        bool isSuccess = TryGetPoint(key, out PointScope? point);
        if (isSuccess) return point;

        return default;
    }

    public PointScope GetStartupPoint() => _startupPoint;

    private PointScope RegisterPoint(IPoint endpoint, Key scopeKey)
    {
        PointScope pointScope = new(endpoint, scopeKey);

        string key = endpoint.ViewModelType.FullName!;
        if (!string.IsNullOrEmpty(endpoint.ViewModelKey))
            key = string.Format("{0}.{1}", key, endpoint.ViewModelKey);

        _points.TryAdd(key, pointScope);

        return pointScope;
    }

    /// <inheritdoc />
    private bool TryGetPoint(string key, out PointScope? point)
    {
        point = default;

        if (_points.TryGetValue(key, out PointScope? concreteScheme))
        {
            point = concreteScheme;

            return true;
        }

        return false;
    }
}