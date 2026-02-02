namespace Forgelum.Pathfinder.Core.Abstractions.Components;

public interface IWindow
{
    void Attach<T>(T element);

    INavigationFrame GetRootFrame();

    void Show();
    void Close();
}
