using System;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPoint
{
    Type ViewModelType { get; }
    string? ViewModelKey { get; }
    Type ViewType { get; }

    IPointOptions Options { get; }
}