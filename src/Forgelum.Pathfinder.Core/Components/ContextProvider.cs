using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Context;
using Forgelum.Pathfinder.Core.Exceptions;

namespace Forgelum.Pathfinder.Core.Components;

public class ContextProvider : IContextProvider
{
    private readonly IRouteContextResolver _resolver;
    private readonly IWindowProvider _windowProvider;

    public ContextProvider(IRouteContextResolver resolver, IWindowProvider windowProvider)
    {
        _resolver = resolver;
        _windowProvider = windowProvider;
    }

    /// <inheritdoc />
    public IRouteContext GetContext(IContextRequest request)
    {
        IWindow window = GetWindow(request.ScopeKey);

        window.Activate();

        INavigationFrame rootFrame = window.GetRootFrame();

        INavigationFrame? frame = rootFrame.FindNestedFrame(request.ContextKey);

        if (frame is null)
        {
            bool isNotFound = request.IsRootContext == false && request.IsSpecifiedContext;

            if (isNotFound)
            {
                throw new ContextNotFoundException(request.ContextKey, 
                    $"Не удалось найти контекст по ключу {request.ContextKey}.");
            }

            return _resolver.Resolve(rootFrame);
        }

        return _resolver.Resolve(frame);
    }

    private IWindow GetWindow(Key key) => _windowProvider.GetWindow(key);
}