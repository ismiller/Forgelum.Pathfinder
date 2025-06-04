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
    private readonly ContextKey _requiredContextKey;
    private IFrameOptions? _frameOptions = null;
    private bool _isStartupScheme = false;
    private Type? _viewModelType = default;
    private Type? _viewType = default;
    private IViewModelRegistrar? _registrar;

    public PointRegistrar(ContextKey contextKey) : this(contextKey, false) { }

    public PointRegistrar() : this(new(), true) { }

    private PointRegistrar(ContextKey contextKey, bool isExecuteInRoot)
    {
        _requiredContextKey = contextKey;
        _isExecuteInRoot = isExecuteInRoot;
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
            IsStrartupPoint = _isStartupScheme
        };

        if (_registrar != null)
            (_registrar as IBuild<IServiceCollection, IServiceCollection>)?.Build(services);

        return new Point(_viewModelType, _viewType, options);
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

        _registrar = new ViewModelRegistrar(viewModelType, this);

        viewModelRegistrar.Invoke(_registrar);

        return this;
    }
}