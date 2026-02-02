using Forgelum.Pathfinder.Core.Abstractions.Displays;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;

namespace Forgelum.Pathfinder.Wpf.Example;

public class ChildPresenter : INavigatable
{
    private readonly IWindowProvider _windowProvider;

    public ChildPresenter(IWindowProvider windowProvider)
    {
        _windowProvider = windowProvider;
    }

    public void CloseWindow()
    {
        IWindow window = _windowProvider.GetWindow(Constants.SubWindowKey);
        window.Close();
    }

    public void Prepare(INavigationArgs args) { }

    public void SetObserver(IViewObserver observer) { }
}
