using Forgelum.Pathfinder.Core.Abstractions.Components;
using System;

namespace Forgelum.Pathfinder.Core.Abstractions.Points;

public interface IPointBlank
{
    IPointBlank SetFrameOptions(IFrameOptions options);

    IPointBlank ExecuteOnlySpecifiedContext();

    IPointBlank SetView(Type viewType);

    IPointRegistrar SetViewModel(Type viewModelType);

    IPointBlank IsRoot();
}