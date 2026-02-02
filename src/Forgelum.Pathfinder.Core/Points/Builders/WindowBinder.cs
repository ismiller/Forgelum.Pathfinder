using System.Collections.Generic;
using System.Linq;

using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Points;

using Microsoft.Extensions.DependencyInjection;

namespace Forgelum.Pathfinder.Core.Points.Builders;

internal class WindowBinder : IWindowBinder, IBuild<IServiceCollection, IEnumerable<IPointMap>>
{
    private readonly List<IWindowRegistrar> _registrars;
    private readonly List<IPointMapBuilder> _pointMaps;

    public WindowBinder() 
    {
        _registrars = [];
        _pointMaps = [];
    }

    public IPointMapBuilder InWindow(IWindowRegistrar registrar)
    {
        _registrars.Add(registrar);

        IPointMapBuilder mapBuilder = new PointMapBuilder(registrar.Key);

        _pointMaps.Add(mapBuilder);

        return mapBuilder;
    }

    ///<inheritdoc />
    public IEnumerable<IPointMap> Build(IServiceCollection services)
    {
        foreach(IWindowRegistrar registrar in _registrars)
            registrar?.Build(services);

        return _pointMaps.Select(b => (b as IBuild<IServiceCollection, IPointMap>)!.Build(services));
    }
}
