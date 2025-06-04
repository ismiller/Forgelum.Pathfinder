using Forgelum.Pathfinder.Core.Abstractions.Points;
using System;

namespace Forgelum.Pathfinder.Core.Points.Models;

/// <inheritdoc />
internal sealed class Point : IPoint
{
    ///<inheritdoc />
    public IPointOptions Options { get; }

    /// <inheritdoc />
    public Type ViewModelType { get; } = null!;

    /// <inheritdoc />
    public Type ViewType { get; } = null!;

    public Point(Type viewModelType, Type viewType, IPointOptions options)
    {
        ArgumentNullException.ThrowIfNull(viewModelType, nameof(viewModelType));
        ArgumentNullException.ThrowIfNull(viewType, nameof(viewType));
        ArgumentNullException.ThrowIfNull(options, nameof(options));

        ViewModelType = viewModelType;
        ViewType = viewType;
        Options = options;
    }
}