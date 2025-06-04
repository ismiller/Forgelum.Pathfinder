using System;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IViewModelRegistrar
{
    IViewModelRegistrar AsScoped();

    IViewModelRegistrar AsSingleton();

    IViewModelRegistrar AsTransient();

    IViewModelRegistrar WithKey(string key);
}