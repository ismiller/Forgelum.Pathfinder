using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.WinUI.Components;
using Microsoft.UI.Xaml.Media.Animation;
using System;

namespace Forgelum.Pathfinder.WinUI.Extensions;

public static class PointRegistrarExtensions
{
    public static IPointRegistrar AddSlideTransitionInfo(this IPointRegistrar blank) 
    {
        return blank.SetFrameOptions(
            FrameOptions.Create<SlideNavigationTransitionInfo>());
    }

    public static IPointRegistrar AddNewWindow(this IPointRegistrar blank, Action<Microsoft.UI.Xaml.Window>? configureWindow = null)
    {
        return blank.SetFrameOptions(
            FrameOptions.CreateDefault().EnableNewWindow(configureWindow));
    }
}
