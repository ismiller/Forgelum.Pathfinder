using Forgelum.Pathfinder.Core;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Displays;
using Forgelum.Pathfinder.Core.Components;
using Forgelum.Pathfinder.WinUI.Extensions;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Linq;

namespace Forgelum.Pathfinder.WinUI.Components;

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

        return NavigateInFrame(viewType, container, frameOptions);
    }

    /// <inheritdoc />
    public INavigationFrame? FindNestedFrame(string contextKey) =>
        this.FindChildren<PathfinderFrame>()
            .FirstOrDefault(c => c.ContextKey == contextKey);

    private IMoveToPointResult OpenInNewWindow(Type viewType, IViewModelContainer container, FrameOptions options)
    {
        // NOTE: Создаем отдельное окно и новый навигационный фрейм, чтобы повторно использовать стандартный механизм NavigateToType
        // NOTE: и корректно применить параметры навигации, не затрагивая состояние текущего окна.
        var window = new Window();
        var rootFrame = new PathfinderFrame
        {
            ContextKey = ContextKey
        };

        window.Content = rootFrame;

        ApplyWindowDefaults(window);
        options.ConfigureWindow?.Invoke(window);

        window.Activate();

        return rootFrame.ExecuteNavigation(viewType, container, FrameOptions.CreateDefault());
    }

    private IMoveToPointResult NavigateInFrame(Type viewType, IViewModelContainer container, FrameOptions options)
    {
        bool isSuccess = NavigateToType(viewType, container, options.Options);

        return new MoveToPointResult
        {
            IsSuccess = isSuccess
        };
    }

    private void ApplyWindowDefaults(Window window)
    {
        // NOTE: Размер окна подбираем по текущему XamlRoot, а если он недоступен, используем безопасный размер по умолчанию.
        double fallbackWidth = 800;
        double fallbackHeight = 600;
        double width = XamlRoot?.Size.Width ?? fallbackWidth;
        double height = XamlRoot?.Size.Height ?? fallbackHeight;

        int targetWidth = (int)Math.Max(width, fallbackWidth);
        int targetHeight = (int)Math.Max(height, fallbackHeight);

        window.AppWindow.MoveAndResize(new Windows.Graphics.RectInt32(100, 100, targetWidth, targetHeight));
        window.Title = window.Title ?? string.Empty;
    }
}
