using System;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Context;
using Forgelum.Pathfinder.Core.Abstractions.Displays;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.Core.Displays;
using Forgelum.Pathfinder.Core.Events;
using Forgelum.Pathfinder.Core.Points.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Forgelum.Pathfinder.Core;

/// <inheritdoc cref="INavigationManager"/>.
public class NavigationManager : INavigationManager
{
    private readonly IContextProvider _contextProvider;
    private readonly IPointProvider _endpointProvider;
    
    protected IServiceProvider ServiceProvider;

    public event EventHandler<NavigationEventArgs>? Navigated;

    /// <summary>
    /// Создает экземпляр <see cref="NavigationManager"/>.
    /// </summary>
    public NavigationManager(IPointProvider endpointProvider, IContextProvider contextProvider, IServiceProvider services)
    {
        ArgumentNullException.ThrowIfNull(endpointProvider, nameof(endpointProvider));
        ArgumentNullException.ThrowIfNull(contextProvider, nameof(contextProvider));
        ArgumentNullException.ThrowIfNull(services, nameof(services));

        _endpointProvider = endpointProvider;
        _contextProvider = contextProvider;
        ServiceProvider = services;
    }

    /// <inheritdoc />
    public void NavigateTo(Type viewModelType, INavigationMessage? message)
    {
        IPointRequest pointRequest = new PointRequest(viewModelType);
        PointScope? requiredPoint = _endpointProvider.GetPoint(pointRequest);

        //TODO: 17.05.25 - сделать проверку в методе GetPoint
        ArgumentNullException.ThrowIfNull(requiredPoint, nameof(requiredPoint));

        IContextRequest contextRequest = BuildContextRequest(requiredPoint);
        IRouteContext context = _contextProvider.GetContext(contextRequest);

        object viewModel = GetViewModel(viewModelType);

        if (viewModel is INavigatable navigatable)
        {
            IPointExecuteRequest executeRequest = BuildEndpointExecuteRequest(requiredPoint.SourcePoint, navigatable, message);
            IMoveToPointResult result = context.MoveToEndpoint(executeRequest);

            if (result.IsSuccess)
            {
                IPointOptions options = requiredPoint.SourcePoint.Options;

                NavigationEventArgs eventArgs = BuildNavigationArgs();
                Navigated?.Invoke(this, eventArgs);
            }
        }
    }

    /// <inheritdoc />
    public void NavigateTo(Type viewModelType, string routeKey, INavigationMessage? message)
    {
        IPointRequest endpointRequest = new PointRequest(viewModelType, routeKey);
        PointScope? requiredPoint = _endpointProvider.GetPoint(endpointRequest);

        //TODO: 17.05.25 - сделать проверку в методе GetPoint
        ArgumentNullException.ThrowIfNull(requiredPoint, nameof(requiredPoint));

        IContextRequest contextRequest = BuildContextRequest(requiredPoint);
        IRouteContext context = _contextProvider.GetContext(contextRequest);

        object viewModel = GetViewModel(viewModelType, routeKey);

        if (viewModel is INavigatable navigatable)
        {
            IPointExecuteRequest executeRequest = BuildEndpointExecuteRequest(requiredPoint.SourcePoint, navigatable, message);
            IMoveToPointResult result = context.MoveToEndpoint(executeRequest);

            if (result.IsSuccess)
            {
                IPointOptions options = requiredPoint.SourcePoint.Options;

                NavigationEventArgs eventArgs = BuildNavigationArgs();
                Navigated?.Invoke(this, eventArgs);
            }
        }
    }

    protected virtual object GetViewModel(Type viewModelType) => ServiceProvider.GetRequiredService(viewModelType);

    protected virtual object GetViewModel(Type viewModelType, string key) => ServiceProvider.GetRequiredKeyedService(viewModelType, key);

    private IContextRequest BuildContextRequest(PointScope scope)
    {
        IPointOptions options = scope.SourcePoint.Options;
        return new ContextRequest
        {
            ContextKey = string.IsNullOrEmpty(options.RequiredContextKey) ? string.Empty : options.RequiredContextKey,
            IsSpecifiedContext = options.IsRequiredSpecifiedContext,
            IsRootContext = options.IsRequiredRootContext,
            ScopeKey = scope.Scope
        };
    }

    private IPointExecuteRequest BuildEndpointExecuteRequest(IPoint endpoint, INavigatable viewModelInstance, INavigationMessage? message)
    {
        return new PointExecutorRequest
        {
            DestinationPoint = endpoint,
            Options = endpoint.Options!.FrameOptions!,
            ViewModelContainer = new ViewModelContainer(viewModelInstance),
            Message = message
        };
    }

    private NavigationEventArgs BuildNavigationArgs()
    {
        return new NavigationEventArgs();
    }
}