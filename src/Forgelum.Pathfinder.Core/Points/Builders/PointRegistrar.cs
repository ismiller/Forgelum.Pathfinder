using System;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.Core.Points.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Forgelum.Pathfinder.Core.Points.Builders;

internal class PointRegistrar : IPointRegistrar, IBuild<IServiceCollection, IPoint>
{
    private readonly bool _isExecuteInRoot = false;
    private readonly Key _requiredContextKey;
    private IFrameOptions? _frameOptions = null;
    private bool _isStartupScheme = false;
    private Type? _viewModelType = default;
    private Type? _viewType = default;
    private IViewModelRegistrar? _registrar;

    public PointRegistrar(Key contextKey) : this(contextKey, false) { }

    public PointRegistrar() : this(new(), true) { }

    private PointRegistrar(Key contextKey, bool isExecuteInRoot)
    {
        _requiredContextKey = contextKey;
        _isExecuteInRoot = isExecuteInRoot;
    }

    ///<inheritdoc />
    public IPointRegistrar AsStartup()
    {
        _isStartupScheme = true;

        return this;
    }

    ///<inheritdoc />
    public IPointRegistrar SetFrameOptions(IFrameOptions options)
    {
        ArgumentNullException.ThrowIfNull(options, nameof(options));

        _frameOptions = options;

        return this;
    }

    ///<inheritdoc />
    public IPointRegistrar SetView(Type viewType)
    {
        ArgumentNullException.ThrowIfNull(viewType, nameof(viewType));

        _viewType = viewType;

        return this;
    }

    ///<inheritdoc />
    public IPointRegistrar SetViewModel(Type viewModelType, Action<IViewModelRegistrar> viewModelRegistrar)
    {
        ArgumentNullException.ThrowIfNull(viewModelType, nameof(viewModelType));
        ArgumentNullException.ThrowIfNull(viewModelRegistrar, nameof(viewModelRegistrar));

        _viewModelType = viewModelType;

        _registrar = new ViewModelRegistrar(viewModelType);

        viewModelRegistrar.Invoke(_registrar);

        return this;
    }

    ///<inheritdoc />
    public IPoint Build(IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(_viewModelType);
        ArgumentNullException.ThrowIfNull(_viewType);

        IPointOptions options = new PointOptions()
        {
            FrameOptions = _frameOptions,
            RequiredContextKey = _requiredContextKey,
            IsRequiredRootContext = _isExecuteInRoot,
            IsStartupPoint = _isStartupScheme
        };

        if (_registrar is not null)
        {
            ServiceDescriptor? descriptor = (_registrar as IBuild<ServiceDescriptor>)?.Build();
            if (descriptor is not null)
            {
                services.Add(descriptor);

                if (descriptor.IsKeyedService && descriptor.ServiceKey is string key)
                    return new Point(_viewModelType, key, _viewType, options);

            }
        }

        return new Point(_viewModelType, _viewType, options);
    }
}