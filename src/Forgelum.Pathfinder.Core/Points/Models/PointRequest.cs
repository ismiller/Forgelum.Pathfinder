using System;
using Forgelum.Pathfinder.Core.Abstractions.Points;

namespace Forgelum.Pathfinder.Core.Points.Models;

/// <inheritdoc />
public class PointRequest : IPointRequest
{
    /// <inheritdoc />
    public Type RequiredViewModelType { get; }

    public string? ViewModelKey { get; }

    public PointRequest(Type viewModelType, string key) : this(viewModelType)
    {
        ViewModelKey = key;
    }

    public PointRequest(Type viewModelType)
    {
        RequiredViewModelType = viewModelType;
    }
}