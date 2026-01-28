using Forgelum.Pathfinder.Core.Abstractions.Components;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;

namespace Forgelum.Pathfinder.WinUI.Components;

public class FrameOptions : IFrameOptions
{
    private readonly Type _transitionIfoType;

    private FrameNavigationOptions? _optionsInstance;

    public bool OpenInNewWindow { get; private set; }

    public Action<Window>? ConfigureWindow { get; private set; }

    public FrameNavigationOptions Options
    {
        get
        {
            _optionsInstance ??= new FrameNavigationOptions()
                {
                    TransitionInfoOverride = Instance(),
                    IsNavigationStackEnabled = false
                };

            return _optionsInstance;
        }
    }

    private FrameOptions(Type transitionInfoType)
    {
        _transitionIfoType = transitionInfoType;
    }

    public static FrameOptions CreateDefault()
    {
        return new FrameOptions(typeof(SuppressNavigationTransitionInfo));
    }

    public static FrameOptions Create<TTransitionInfo>()
        where TTransitionInfo : NavigationTransitionInfo
    {
        return new FrameOptions(typeof(TTransitionInfo));
    }

    public FrameOptions EnableNewWindow(Action<Window>? configureWindow = null)
    {
        OpenInNewWindow = true;
        ConfigureWindow = configureWindow;

        return this;
    }

    private NavigationTransitionInfo Instance()
    {
        object? instance = Activator.CreateInstance(_transitionIfoType);
        ArgumentNullException.ThrowIfNull(instance, nameof(instance));

        NavigationTransitionInfo? info = instance as NavigationTransitionInfo;
        ArgumentNullException.ThrowIfNull(info, nameof(info));

        return info;
    }
}
