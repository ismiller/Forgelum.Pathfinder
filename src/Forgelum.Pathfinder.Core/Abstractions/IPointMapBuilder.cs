using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Components;
using System;

namespace Forgelum.Pathfinder.Core.Abstractions;

public interface IPointMapBuilder
{
    IPointMapBuilder AttachSchemeToContext(ContextKey contextKey, Action<IPointBinder> pointBinder);

    IPointMapBuilder AttachSchemeToRoot(Action<IPointBinder> pointBinder);
}