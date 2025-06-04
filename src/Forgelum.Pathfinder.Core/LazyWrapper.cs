using Forgelum.Pathfinder.Core.Abstractions;
using System;

namespace Forgelum.Pathfinder.Core;

public class LazyWrapper<T> : ILazy<T> where T : class
{
    private readonly Lazy<T> _lazy;

    public LazyWrapper(Func<T> factory) => _lazy = new Lazy<T>(factory);

    public T Value => _lazy.Value;
}
