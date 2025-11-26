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
        FrameOptions defaultOptions = FrameOptions.CreateDefault();
        if (options is FrameOptions frameOptions)
        {
            defaultOptions = frameOptions;
        }

        bool isSuccess = NavigateToType(viewType, container, defaultOptions.Options);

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