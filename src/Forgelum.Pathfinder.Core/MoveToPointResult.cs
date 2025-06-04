using Forgelum.Pathfinder.Core.Abstractions;

namespace Forgelum.Pathfinder.Core;

/// <inheritdoc />
public class MoveToPointResult : IMoveToPointResult
{
    /// <inheritdoc />
    public bool IsSuccess { get; init; }
}