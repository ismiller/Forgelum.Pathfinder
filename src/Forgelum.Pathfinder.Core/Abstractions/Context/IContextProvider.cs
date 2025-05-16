namespace Forgelum.Pathfinder.Core.Abstractions.Context;

public interface IContextProvider
{
    IRouteContext GetContext(IContextRequest request);
}