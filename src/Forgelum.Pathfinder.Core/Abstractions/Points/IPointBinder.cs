using System;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointBinder
{
    IPointRegistrar AddPoint();
}