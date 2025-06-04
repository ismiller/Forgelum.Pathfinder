using System;

namespace Forgelum.Pathfinder.Core.Exceptions;

public class PointNotFoundException : Exception
{
    public PointNotFoundException() : base() { }

    public PointNotFoundException(string message) : base(message) { }
}