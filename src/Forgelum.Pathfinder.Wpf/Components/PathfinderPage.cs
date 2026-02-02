using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Displays;
using Forgelum.Pathfinder.Core.Components;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Forgelum.Pathfinder.Wpf.Components;

public class PathfinderPage : Page, INavigationPage, IDisposable
{
    private readonly IViewObserver _observer;
    private readonly IViewObserverCaller _observerCaller;
    private INavigatable? _viewModel;

    protected PathfinderPage()
    {
        ShowsNavigationUI = false;
        var observer = new ViewObserver();
        _observerCaller = observer;
        _observer = observer;

        Initialized += AstrolabePage_OnLoading;
        Loaded += AstrolabePage_OnLoaded;
        Unloaded += AstrolabePage_OnUnloaded;
    }

    public INavigatable? ViewModel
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

    internal void OnInternaNavigatedTo(object sender, NavigationEventArgs e)
    {
        if (e.ExtraData is IViewModelContainer container)
        {
            ViewModel = container.ViewModel;
            DataContext = ViewModel;
            ViewModel.SetObserver(_observer);
        }

        _observerCaller?.ViewCreated();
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
            Initialized -= AstrolabePage_OnLoading;
            Loaded -= AstrolabePage_OnLoaded;
            NavigationService.Navigated -= OnInternaNavigatedTo;
            Unloaded -= AstrolabePage_OnUnloaded;
        }
    }

    /// <inheritdoc />
    protected void OnNavigatedFrom(object sender, NavigationEventArgs e)
    {
        _observerCaller?.ViewLeft();
    }

    /// <inheritdoc />
    protected void OnNavigatedTo(object sender, NavigationEventArgs e)
    {
        if (e.ExtraData is IViewModelContainer container)
        {
            ViewModel = container.ViewModel;
            DataContext = ViewModel;
            ViewModel.SetObserver(_observer);
        }

        _observerCaller?.ViewCreated();
    }

    /// <inheritdoc />
    protected void OnNavigatingFrom(object sender, NavigatingCancelEventArgs e)
    {
        _observerCaller?.ViewLeave();
    }

    /// <summary>
    /// Обрабатывает событие установки модели представления.
    /// </summary>
    protected virtual void OnViewModelSet()
    {

    }

    private void AstrolabePage_OnLoaded(object sender, RoutedEventArgs e)
    {
        if (NavigationService is not null)
        {
            NavigationService.Navigated += OnNavigatedFrom;
            NavigationService.Navigating += OnNavigatingFrom;
            NavigationService.LoadCompleted += OnNavigatedTo;
        }

        _observerCaller?.ViewLoaded();
    }

    private void AstrolabePage_OnLoading(object? sender, EventArgs args)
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