using System;
using System.Collections;
using System.Collections.Generic;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core.Points;

internal sealed class PointMap : IPointMap
{
    private readonly Dictionary<string, IPoint> _endpoints;
    private readonly Key _scopeKey;

    public PointMap(Key scope)
    {
        _endpoints = [];
        _scopeKey = scope;
    }

    public Key ScopeKey => _scopeKey;

    /// <inheritdoc />
    public IEnumerator<IPoint> GetEnumerator()
    {
        return _endpoints.Values.GetEnumerator();
    }

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator()
    {
        return _endpoints.Values.GetEnumerator();
    }

    public void RegisterPoint(IPoint endpoint)
    {
        string key = endpoint.ViewModelType.FullName!;
        _endpoints.Add(key, endpoint);
    }

    /// <inheritdoc />
    public bool TryGetPoint(Type viewModelType, out IPoint? endpoint)
    {
        endpoint = default;
        ArgumentNullException.ThrowIfNull(viewModelType, nameof(viewModelType));
        string key = viewModelType.FullName!;
        if (_endpoints.TryGetValue(key, out IPoint? concreteScheme))
        {
            endpoint = concreteScheme;

            return true;
        }

        return false;
    }
}