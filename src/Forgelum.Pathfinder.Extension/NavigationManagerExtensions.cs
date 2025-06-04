using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Displays;
using System;

namespace Forgelum.Pathfinder.Extension;

public static class NavigationManagerExtensions
{
    public static void NavigateTo<TViewModel>(this INavigationManager navigator, INavigationMessage message)
        where TViewModel : INavigatable
    {
        navigator.NavigateTo(typeof(TViewModel), message);
    }

    public static void NavigateTo<TViewModel>(this INavigationManager navigator)
        where TViewModel : INavigatable
    {
        navigator.NavigateTo(typeof(TViewModel), default);
    }

    public static void NavigateTo(this INavigationManager navigator, Type viewModelType)
    {
        navigator.NavigateTo(viewModelType, default);
    }
}