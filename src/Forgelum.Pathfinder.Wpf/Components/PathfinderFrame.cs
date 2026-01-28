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
        .Register<string, PathfinderFrame>(nameof(ContextKey), new ContextKey());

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
    }

    private void AstrolabeFrame_Unloaded(object sender, RoutedEventArgs e)
    {
        Unloaded -= AstrolabeFrame_Unloaded;
        FrameUnloaded?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    public IMoveToPointResult ExecuteNavigation(Type viewType, IViewModelContainer container, IFrameOptions options)
    {
        FrameOptions frameOptions = options as FrameOptions ?? FrameOptions.CreateDefault();

        if (frameOptions.OpenInNewWindow)
        {
            return OpenInNewWindow(viewType, container, frameOptions);
        }

        return NavigateInFrame(viewType, container);
    }

    /// <inheritdoc />
    public INavigationFrame? FindNestedFrame(string contextKey) =>
        this.FindChildren<PathfinderFrame>()
            .FirstOrDefault(c => c.ContextKey == contextKey);

    private IMoveToPointResult OpenInNewWindow(Type viewType, IViewModelContainer container, FrameOptions options)
    {
        // NOTE: Создаем отдельное окно и новый навигационный фрейм, чтобы повторно использовать стандартный пайплайн навигации
        // NOTE: и корректно передать контейнер модели представления без вмешательства в контекст текущего окна.
        PathfinderFrame frame = new()
        {
            ContextKey = ContextKey
        };

        Window window = new()
        {
            Content = frame
        };

        Window? owner = Window.GetWindow(this);
        if (owner is not null)
        {
            window.Owner = owner;
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            window.Width = owner.Width;
            window.Height = owner.Height;
            window.MinWidth = owner.MinWidth;
            window.MinHeight = owner.MinHeight;
            window.Title = owner.Title;
        }

        options.ConfigureWindow?.Invoke(window);
        window.Show();

        return frame.ExecuteNavigation(viewType, container, FrameOptions.CreateDefault());
    }

    private IMoveToPointResult NavigateInFrame(Type viewType, IViewModelContainer container)
    {
        object? view = Activator.CreateInstance(viewType);

        ArgumentNullException.ThrowIfNull(view, nameof(view));

        if (view is PathfinderPage page)
        {
            NavigationService.Navigated += page.OnInternaNavigatedTo;
        }

        bool isSuccess = NavigationService.Navigate(view, container);

        return new MoveToPointResult
        {
            IsSuccess = isSuccess
        };
    }
}
