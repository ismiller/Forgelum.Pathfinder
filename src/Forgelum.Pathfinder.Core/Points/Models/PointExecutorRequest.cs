using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Components;
using Forgelum.Pathfinder.Core.Abstractions.Displays;
using Forgelum.Pathfinder.Core.Abstractions.Points;

namespace Forgelum.Pathfinder.Core.Points.Models;

///<inheritdoc />
internal class PointExecutorRequest : IPointExecuteRequest
{
    ///<inheritdoc />
    public IPoint DestinationPoint { get; set; } = null!;

    ///<inheritdoc />
    public IViewModelContainer ViewModelContainer { get; set; } = null!; 
    
    ///<inheritdoc />
    public IFrameOptions Options { get; set; } = null!;

    public INavigationMessage? Message { get; set; }
}