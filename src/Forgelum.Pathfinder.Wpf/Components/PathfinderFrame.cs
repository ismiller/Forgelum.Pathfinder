using Forgelum.Pathfinder.Core;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Displays;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.Wpf.Extensions;
using System.Windows;
using System.Windows.Controls;


namespace Forgelum.Pathfinder.Wpf.Components;

public class PathfinderFrame : Frame, INavigationFrame
{
    public static DependencyProperty ContextKeyProperty = DependencyPropertyCreator
        .Register<string, PathfinderFrame>(nameof(ContextKey), new Key());

    /// <inheritdoc />
    public string ContextKey
    {
        get => (string)GetValue(ContextKeyProperty);
        set => SetValue(ContextKeyProperty, value);
    }

    public event EventHandler? FrameUnloaded;

    public PathfinderFrame() : base()
    {
        Unloaded += AstrolabeFrame_Unloaded;
        NavigationUIVisibility = System.Windows.Navigation.NavigationUIVisibility.Hidden;
    }

    private void AstrolabeFrame_Unloaded(object sender, RoutedEventArgs e)
    {
        Unloaded -= AstrolabeFrame_Unloaded;
        FrameUnloaded?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    public IMoveToPointResult ExecuteNavigation(Type viewType, IViewModelContainer container, IFrameOptions options)
    {
        object? view = Activator.CreateInstance(viewType);

        ArgumentNullException.ThrowIfNull(view, nameof(view));

        PathfinderPage? page = view as PathfinderPage;
        if (page is not null)
            NavigationService.Navigated += page.OnInternaNavigatedTo;

        bool isSuccess = NavigationService.Navigate(view, container);

        return new MoveToPointResult
        {
            IsSuccess = isSuccess
        };
    }

    /// <inheritdoc />
    public INavigationFrame? FindNestedFrame(string contextKey) =>
        this.FindChildren<PathfinderFrame>()
            .FirstOrDefault(c => c.ContextKey == contextKey);
}