using Forgelum.Pathfinder.Core.Abstractions.Displays;
using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;

namespace Forgelum.MonkeyTask.Presentation.Presentation;

public class ShelPresenter : INavigatable
{
    private readonly INavigationManager _navigationManager;

    public ShelPresenter(INavigationManager navigationManager)
    {
        _navigationManager = navigationManager;
    }

    public void OpenChildWindow()
    {
        _navigationManager.NavigateTo(typeof(ChildPresenter), null);
    }

    public void Prepare(INavigationArgs args) { }

    public void SetObserver(IViewObserver observer) { }
}
