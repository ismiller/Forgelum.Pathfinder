using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.WinUI.Components;
using Microsoft.UI.Xaml.Media.Animation;

namespace Forgelum.Pathfinder.WinUI.Extensions;

public static class PointRegistrarExtensions
{
    public static IPointRegistrar AddSlideTransitionInfo(this IPointRegistrar blank) 
    {
        return blank.SetFrameOptions(
            FrameOptions.Create<SlideNavigationTransitionInfo>());
    }
}