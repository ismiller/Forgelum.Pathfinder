using Forgelum.Pathfinder.Core.Abstractions.Points;
using System;

namespace Forgelum.Pathfinder.Core.Points;

/// <inheritdoc />
internal class PointProvider : IPointProvider
{
    private readonly IPointMap _pointMap;

    public PointProvider(IPointMap endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints, nameof(endpoints));

        _pointMap = endpoints;
    }

    /// <inheritdoc />
    public IPoint? GetPoint(IPointRequest request)
    {
        bool isSuccess = _pointMap.TryGetPoint(request.RequiredViewModelType, out IPoint? endpoint);
        if (isSuccess)
        {
            return endpoint;
        }

        return default;
    }
}