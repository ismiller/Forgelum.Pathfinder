using System;
using System.Collections.Generic;

using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointMap : IEnumerable<IPoint>
{
    Key ScopeKey { get; }

    bool TryGetPoint(Type viewModelType, out IPoint? point);

    void RegisterPoint(IPoint point);
}