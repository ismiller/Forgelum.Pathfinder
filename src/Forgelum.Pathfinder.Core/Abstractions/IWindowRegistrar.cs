using Forgelum.Pathfinder.Core.Components;

using Microsoft.Extensions.DependencyInjection;

namespace Forgelum.Pathfinder.Core.Abstractions;

public interface IWindowRegistrar : IBuild<IServiceCollection, IServiceCollection>
{
    public Key Key { get; }
    public bool Primary { get; }
    public bool UniqueInstance { get; }
}
