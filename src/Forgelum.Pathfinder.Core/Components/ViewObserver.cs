using System;
using Forgelum.Pathfinder.Core.Abstractions.Components;

namespace Forgelum.Pathfinder.Core.Components;

/// <inheritdoc cref="IViewObserver"/>
public sealed class ViewObserver : IViewObserver, IViewObserverCaller
{
    private Action _viewCreatedCallback = null!;
    private Action _viewLeaveCallback = null!;
    private Action _viewLeftCallback = null!;
    private Action _viewLoadedCallback = null!;
    private Action _viewLoadingCallback = null!;
    private Action _viewUnloadedCallback = null!;

    //TODO: не реализована отписка от событий

    /// <inheritdoc />
    public void ListenViewCreated(Action callback)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));

        _viewCreatedCallback = callback;
    }

    /// <inheritdoc />
    public void ListenViewLeave(Action callback)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));

        _viewLeaveCallback = callback;
    }

    /// <inheritdoc />
    public void ListenViewLeft(Action callback)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));

        _viewLeftCallback = callback;
    }

    /// <inheritdoc />
    public void ListenViewLoaded(Action callback)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));

        _viewLoadedCallback = callback;
    }

    /// <inheritdoc />
    public void ListenViewLoading(Action callback)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));

        _viewLoadingCallback = callback;
    }

    /// <inheritdoc />
    public void ListenViewUnloaded(Action callback)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));

        _viewUnloadedCallback = callback;
    }

    void IViewObserverCaller.ViewCreated() => _viewCreatedCallback?.Invoke();

    void IViewObserverCaller.ViewLeave() => _viewLeaveCallback?.Invoke();

    void IViewObserverCaller.ViewLeft() => _viewLeftCallback?.Invoke();

    void IViewObserverCaller.ViewLoaded() => _viewLoadedCallback?.Invoke();

    void IViewObserverCaller.ViewLoading() => _viewLoadingCallback?.Invoke();

    void IViewObserverCaller.ViewUnloaded() => _viewUnloadedCallback?.Invoke();
}