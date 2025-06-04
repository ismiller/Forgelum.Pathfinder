using System;

namespace Forgelum.Pathfinder.Core.Exceptions;

public class ExtractNavigationMessageException : Exception
{
    public ExtractNavigationMessageException() : base() { }

    public ExtractNavigationMessageException(string message) : base(message) { }
}