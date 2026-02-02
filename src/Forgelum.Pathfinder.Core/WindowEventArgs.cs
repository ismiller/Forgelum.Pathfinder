using System;

using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core;

public class WindowEventArgs : EventArgs
{
    public WindowEventArgs(Key scopeKey) => Scope = scopeKey;

    public Key Scope {  get; }
}
