using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Displays;
using Forgelum.Pathfinder.Core.Components;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;

namespace Forgelum.Pathfinder.WinUI.Components;

public class PathfinderPage : Page, INavigationPage, IDisposable
{
    private readonly IViewObserver _observer;
    private readonly IViewObserverCaller _observerCaller;
    private INavigatable? _viewModel;

    protected PathfinderPage()
    {
        var observer = new ViewObserver();
        _observerCaller = observer;
        _observer = observer;

        Loading += AstrolabePage_OnLoading;
        Loaded += AstrolabePage_OnLoaded;
        Unloaded += AstrolabePage_OnUnloaded;
    }

    private INavigatable? ViewModel
    {
        get => _viewModel;
        set
        {
            if (_viewModel == value)
            {
                return;
            }

            _viewModel = value;
            DataContext = _viewModel;
            OnViewModelSet();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            Loading -= AstrolabePage_OnLoading;
            Loaded -= AstrolabePage_OnLoaded;
            Unloaded -= AstrolabePage_OnUnloaded;
        }
    }

    /// <inheritdoc />
    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        _observerCaller?.ViewLeft();

        base.OnNavigatedFrom(e);
    }

    /// <inheritdoc />
    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is IViewModelContainer container)
        {
            ViewModel = container.ViewModel;
            DataContext = ViewModel;
            ViewModel.SetObserver(_observer);
        }

        _observerCaller?.ViewCreated();
    }

    /// <inheritdoc />
    protected override void OnNavigatingFrom(NavigatingCancelEventArgs e)
    {
        _observerCaller?.ViewLeave();

        base.OnNavigatingFrom(e);
    }

    /// <summary>
    /// Обрабатывает событие установки модели представления.
    /// </summary>
    protected virtual void OnViewModelSet()
    {
    }

    private void AstrolabePage_OnLoaded(object sender, RoutedEventArgs e)
    {
        _observerCaller?.ViewLoaded();
    }

    private void AstrolabePage_OnLoading(FrameworkElement sender, object args)
    {
        _observerCaller?.ViewLoading();
    }

    private void AstrolabePage_OnUnloaded(object sender, RoutedEventArgs e)
    {
        _observerCaller?.ViewUnloaded();
    }

    /// <summary>
    /// Деструктор.
    /// </summary>
    ~PathfinderPage()
    {
        Dispose(false);
    }
}