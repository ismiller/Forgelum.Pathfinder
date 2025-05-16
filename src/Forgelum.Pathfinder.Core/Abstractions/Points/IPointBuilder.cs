namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointBuilder
{
    IPointBlank AttachSchemeToContext(string contextKey);

    IPointBlank AttachSchemeToRoot();
}