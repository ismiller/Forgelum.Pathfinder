using Forgelum.Pathfinder.Core.Abstractions.Displays;

namespace Forgelum.Pathfinder.Core.Displays;

/// <inheritdoc />
internal sealed class ViewModelContainer : IViewModelContainer
{
    /// <inheritdoc />
    public INavigatable ViewModel { get; }

    public ViewModelContainer(INavigatable navigatable)
    {
        ViewModel = navigatable;
    }
}