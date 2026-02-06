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

    public string? ViewModelKey { get; }

    /// <inheritdoc />
    public Type ViewType { get; } = null!;

    public Point(Type viewModelType, string viewModelKey, Type viewType, IPointOptions options)
        : this (viewModelType, viewType, options)
    {
        ViewModelKey = viewModelKey;
    }

    public Point(Type viewModelType, Type viewType, IPointOptions options)
    {
        ViewModelType = viewModelType;
        ViewType = viewType;
        Options = options;
    }
}