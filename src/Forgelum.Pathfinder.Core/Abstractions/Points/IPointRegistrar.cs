namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointRegistrar
{
    IPointBlank AsScoped();

    IPointBlank AsSingleton();

    IPointBlank AsTransient();

    IPointBlank AsKeyedScoped(string key);

    IPointBlank AsKeyedSingleton(string key);

    IPointBlank AsKeyedTransient(string key);
}