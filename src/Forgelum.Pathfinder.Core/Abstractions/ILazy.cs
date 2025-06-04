namespace Forgelum.Pathfinder.Core.Abstractions;

public interface ILazy<T> where T : class
{
    T Value { get; }
}
