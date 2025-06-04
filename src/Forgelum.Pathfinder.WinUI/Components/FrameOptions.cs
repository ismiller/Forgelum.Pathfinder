using Forgelum.Pathfinder.Core.Abstractions.Components;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;

namespace Forgelum.Pathfinder.WinUI.Components;

public class FrameOptions : IFrameOptions
{
    private Type _transitionIfoType;
    private FrameNavigationOptions _optionsInstance;

    public FrameNavigationOptions Options
    {
        get
        {
            if (_optionsInstance is null)
                _optionsInstance = new FrameNavigationOptions()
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

    private NavigationTransitionInfo Instance()
    {
        object instance = Activator.CreateInstance(_transitionIfoType);
        ArgumentNullException.ThrowIfNull(instance, nameof(instance));

        NavigationTransitionInfo info = instance as NavigationTransitionInfo;
        ArgumentNullException.ThrowIfNull(info, nameof(info));

        return info;
    }
}