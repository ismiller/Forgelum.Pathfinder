using Forgelum.Pathfinder.Core.Abstractions.Components;
using System;
using System.Windows;

namespace Forgelum.Pathfinder.Wpf.Components;

public class FrameOptions : IFrameOptions
{
    public bool OpenInNewWindow { get; private set; }

    public Action<Window>? ConfigureWindow { get; private set; }

    public static FrameOptions CreateDefault()
    {
        return new FrameOptions();
    }

    public FrameOptions EnableNewWindow(Action<Window>? configureWindow = null)
    {
        OpenInNewWindow = true;
        ConfigureWindow = configureWindow;

        return this;
    }
}
