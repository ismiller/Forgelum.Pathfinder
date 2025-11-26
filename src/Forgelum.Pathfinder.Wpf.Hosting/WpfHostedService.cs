using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Exceptions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Windows;
using System.Windows.Threading;

namespace Forgelum.Pathfinder.Wpf.Hosting;

public class WpfHostedService<TApplication> : IHostedService, IDisposable
    where TApplication : Application, new()
{
    private readonly IHostApplicationLifetime _hostApplicationLifetime;
    private readonly INavigationManager _navigationManager;
    private readonly IPointMap _points;
    private readonly ILogger _logger;

    public WpfHostedService(
        IHostApplicationLifetime hostApplicationLifetime,
        INavigationManager navigationManager,
        IPointMap points,
        ILogger<WpfHostedService<TApplication>> logger)
    {
        _hostApplicationLifetime = hostApplicationLifetime;
        _navigationManager = navigationManager;
        _points = points;
        _logger = logger;
    }

    public void Dispose() { }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        var thread = new Thread(AppStart);
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private void AppStart()
    {
        var dispatcherContext = new DispatcherSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(dispatcherContext);

        var app = new TApplication();
        app.DispatcherUnhandledException += App_DispatcherUnhandledException;

        IPoint? endpoint = _points.FirstOrDefault(s => s.Options.IsStrartupPoint);
        if (endpoint is null)
            throw new PointNotFoundException("Не найден маршрут для первичной навигации.");

        _navigationManager.NavigateTo(endpoint.ViewModelType, default);

        app.Run();
            
        _hostApplicationLifetime.StopApplication();
    }

    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        _logger.LogWarning(e.Exception, "Возникло необработанное исключение.");
        e.Handled = true; // Если хочешь, чтобы приложение не падало
    }
}
