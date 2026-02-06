using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core.Points;

internal sealed class PointMap : IPointMap
{
    private readonly List<KeyValuePair<string, IPoint>> _endpoints;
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
        return _endpoints.Select(p => p.Value).GetEnumerator();
    }

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator()
    {
        return _endpoints.Select(p => p.Value).GetEnumerator();
    }

    public void RegisterPoint(IPoint endpoint)
    {
        string key = endpoint.ViewModelType.FullName!;

        _endpoints.Add(new KeyValuePair<string, IPoint>(key, endpoint));
    }

    /// <inheritdoc />
    public bool TryGetPoint(Type viewModelType, out List<IPoint> endpoint)
    {
        ArgumentNullException.ThrowIfNull(viewModelType, nameof(viewModelType));
        string key = viewModelType.FullName!;

        endpoint = [.. _endpoints.Where(p => p.Key == key).Select(p => p.Value)];

        return endpoint.Count > 0;
    }
}