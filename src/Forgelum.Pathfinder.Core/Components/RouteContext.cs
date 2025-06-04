using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Context;
using Forgelum.Pathfinder.Core.Abstractions.Displays;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using System;

namespace Forgelum.Pathfinder.Core.Components;

internal sealed class RouteContext : IRouteContext
{
    private INavigationFrame? _frame;

    public bool IsActive { get; private set; }

    public RouteContext(INavigationFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame, nameof(frame));

        _frame = frame;
        _frame.FrameUnloaded += NavigationFrame_Unloaded;
        IsActive = true;
    }

    /// <inheritdoc />
    public IMoveToPointResult MoveToEndpoint(IPointExecuteRequest request)
    {
        if (IsActive == false || _frame is null)
        {
            return new MoveToPointResult() { IsSuccess = false };
        }

        INavigatable viewModel = request.ViewModelContainer.ViewModel;

        IMoveToPointResult result = _frame.ExecuteNavigation(request.DestinationPoint.ViewType, request.ViewModelContainer, request.Options);

        if (result.IsSuccess)
        {
            viewModel.Prepare(new NavigationArgs(request.Message ?? null));
        }

        return result;
    }

    private void NavigationFrame_Unloaded(object sender, EventArgs args)
    {
        if (_frame is not null)
            _frame.FrameUnloaded -= NavigationFrame_Unloaded;

        IsActive = false;
        _frame = null;
    }
}