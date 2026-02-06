using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core.Abstractions.Components;

public interface IWindow
{
    Key Scope { get; }

    void Attach<T>(T element);

    INavigationFrame GetRootFrame();

    void Show();
    void Close();
}
