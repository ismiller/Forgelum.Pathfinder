using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Context;
using Forgelum.Pathfinder.Core.Extensions;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Forgelum.Pathfinder.Core.Components;

public class RouteContextResolver : IRouteContextResolver
{
    private readonly ILogger<RouteContextResolver> _logger;

    private readonly Dictionary<Key, IRouteContext> _contextCache;

    public RouteContextResolver(ILogger<RouteContextResolver> logger)
    {
        _logger = logger;
        _contextCache = [];
    }

    /// <inheritdoc />
    public IRouteContext Resolve(INavigationFrame frame)
    {
        Key key = frame.ContextKey;
        IRouteContext? context = ScanCache(key);

        if (context is null)
        {
            context = new RouteContext(frame);
            _contextCache.Add(key, context);
        }

        return context!;
    }

    private IRouteContext? ScanCache(Key key)
    {
        bool exist = _contextCache.TryGetValue(key, out IRouteContext? context);

        _logger.WriteIf(exist,
            l => l.LogDebug("Запрашиваемый контекст {ContextKey} найден в кеше", key),
            l => l.LogDebug("Запрашиваемый контекст {ContextKey} не найден в кеше", key));

        if (context is not null && context.IsActive == false)
        {
            _logger.LogDebug("Запрашиваемый контекст {ContextKey} не активен", key);

            _contextCache.Remove(key);

            _logger.LogTrace("Контекст {ContextKey} удален из кеша.", key);

            return null;
        }

        return context;
    }
}