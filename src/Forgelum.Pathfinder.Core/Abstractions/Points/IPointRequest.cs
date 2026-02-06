using System;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointRequest
{
    Type RequiredViewModelType { get; }
    string? ViewModelKey { get; }
}