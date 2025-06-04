using Forgelum.Pathfinder.Core.Abstractions.Components;
using System;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointRegistrar
{
    IPointRegistrar SetFrameOptions(IFrameOptions options);

    IPointRegistrar SetView(Type viewType);

    IPointRegistrar SetViewModel(Type viewModelType, Action<IViewModelRegistrar> viewModelRegistrar);

    IPointRegistrar AsStartup();
}