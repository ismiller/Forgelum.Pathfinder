namespace Forgelum.Pathfinder.Core.Abstractions;

public interface IBuild<out T> where T : class
{
    T Build();
}

public interface IBuild<in P, out T> where T : class
{
    T Build(P parameter);
}