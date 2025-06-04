using System;
using Forgelum.Pathfinder.Core.Abstractions.Points;

namespace Forgelum.Pathfinder.Core.Points.Models;

/// <inheritdoc />
public class PointRequest : IPointRequest
{
    /// <inheritdoc />
    public Type RequiredViewModelType { get; }

    public PointRequest(Type viewModelType)
    {
        ArgumentNullException.ThrowIfNull(viewModelType, nameof(viewModelType));

        RequiredViewModelType = viewModelType;
    }
}