using System;

using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Microsoft.Extensions.DependencyInjection;

namespace Forgelum.Pathfinder.Core.Points.Builders;

internal class ViewModelRegistrar : IViewModelRegistrar, IBuild<IServiceCollection, IServiceCollection>
{
    private string? _serviceKey;
    private ServiceLifetime _lifetime = ServiceLifetime.Singleton;
    private readonly Type _viewModelType;
    private readonly IPointRegistrar _blank;

    internal ViewModelRegistrar(Type viewModelType, IPointRegistrar blank)
    {
        _viewModelType = viewModelType;
        _blank = blank;
    }

    public IViewModelRegistrar WithKey(string key)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(key, nameof(key));

        _serviceKey = key;

        return this;
    }

    public IViewModelRegistrar AsScoped() => SetLifeTime(ServiceLifetime.Scoped);

    public IViewModelRegistrar AsSingleton() => SetLifeTime(ServiceLifetime.Singleton);

    public IViewModelRegistrar AsTransient() => SetLifeTime(ServiceLifetime.Transient);

    ///<inheritdoc />
    public IServiceCollection Build(IServiceCollection service)
    {
        if (_serviceKey is null)
            service.Add(new ServiceDescriptor(_viewModelType, _viewModelType, _lifetime));
        
        service.Add(new ServiceDescriptor(_viewModelType, _serviceKey, _viewModelType, _lifetime));

        return service;
    }

    private IViewModelRegistrar SetLifeTime(ServiceLifetime lifetime)
    {
        _lifetime = lifetime;

        return this;
    }
}