using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core.Abstractions;

public interface IWindowProvider
{
    IWindow GetWindow(Key scopeKey);
}
