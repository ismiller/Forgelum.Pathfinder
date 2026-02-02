using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core.Points.Models;

public class PointScope 
{
    internal PointScope(IPoint source, Key scope)
    {
        SourcePoint = source;
        Scope = scope;  
    }

    public IPoint SourcePoint { get; }
    public Key Scope { get; }
}
