using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Wpf.Components;
using System;
using System.Windows;

namespace Forgelum.Pathfinder.Wpf.Extensions;

public static class PointRegistrarExtensions
{
    public static IPointRegistrar AddNewWindow(this IPointRegistrar blank, Action<Window>? configureWindow = null)
    {
        return blank.SetFrameOptions(
            FrameOptions.CreateDefault().EnableNewWindow(configureWindow));
    }
}
