using System;

using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Microsoft.Extensions.DependencyInjection;

namespace Forgelum.Pathfinder.Core.Points.Builders;

internal class ViewModelRegistrar : IViewModelRegistrar, IBuild<ServiceDescriptor>
{
    private string? _serviceKey;
    private ServiceLifetime _lifetime = ServiceLifetime.Singleton;
    private readonly Type _viewModelType;

    internal ViewModelRegistrar(Type viewModelType)
    {
        _viewModelType = viewModelType;
    }

    ///<inheritdoc />
    public IViewModelRegistrar WithKey(string key)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(key, nameof(key));

        _serviceKey = key;

        return this;
    }

    ///<inheritdoc />
    public IViewModelRegistrar AsScoped() => SetLifeTime(ServiceLifetime.Scoped);

    ///<inheritdoc />
    public IViewModelRegistrar AsSingleton() => SetLifeTime(ServiceLifetime.Singleton);

    ///<inheritdoc />
    public IViewModelRegistrar AsTransient() => SetLifeTime(ServiceLifetime.Transient);

    ///<inheritdoc />
    public ServiceDescriptor Build()
    {
        if (_serviceKey is null)
            return new ServiceDescriptor(_viewModelType, _viewModelType, _lifetime);

        return new ServiceDescriptor(_viewModelType, _serviceKey, _viewModelType, _lifetime);
    }

    private IViewModelRegistrar SetLifeTime(ServiceLifetime lifetime)
    {
        _lifetime = lifetime;

        return this;
    }
}