using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Displays;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using System;

namespace Forgelum.Pathfinder.Extension;

public static class PointRegistrarExtensions
{
    public static IPointRegistrar AddRoute<TViewModel, TView>(this IPointRegistrar blank, Action<IViewModelRegistrar> viewModelRegistrar) 
        where TViewModel : INavigatable
        where TView : INavigationPage
    {
        return blank.SetView(typeof(TView))
                    .SetViewModel(typeof(TViewModel), viewModelRegistrar);
    }
}