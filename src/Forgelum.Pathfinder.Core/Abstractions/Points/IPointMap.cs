using System;
using System.Collections.Generic;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointMap : IEnumerable<IPoint>
{
    bool TryGetPoint(Type viewModelType, out IPoint? point);

    void RegisterPoint(IPoint point);
}