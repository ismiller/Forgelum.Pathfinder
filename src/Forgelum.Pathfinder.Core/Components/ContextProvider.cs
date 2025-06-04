using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Context;
using Forgelum.Pathfinder.Core.Exceptions;

namespace Forgelum.Pathfinder.Core.Components;

public class ContextProvider : IContextProvider
{
    private readonly IRouteContextResolver _resolver;
    private readonly ILazy<IWindow> _window;

    public ContextProvider(IRouteContextResolver resolver, ILazy<IWindow> window)
    {
        _resolver = resolver;
        _window = window;
    }

    /// <inheritdoc />
    public IRouteContext GetContext(IContextRequest request)
    {
        INavigationFrame rootFrame = GetRootFrame();

        INavigationFrame? frame = rootFrame.FindNestedFrame(request.RequiredContextKey);

        if (frame is null)
        {
            bool isNotFound = request.IsRequiredRootContext == false && request.IsRequiredSpecifiedContext;

            if (isNotFound)
            {
                throw new ContextNotFoundException(request.RequiredContextKey, 
                    $"Не удалось найти контекст по ключу {request.RequiredContextKey}.");
            }

            return _resolver.Resolve(rootFrame);
        }

        return _resolver.Resolve(frame);
    }

    private INavigationFrame GetRootFrame() => _window.Value.GetRootFrame();
}