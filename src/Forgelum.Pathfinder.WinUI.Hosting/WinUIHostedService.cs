using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Abstractions.Points;
using Forgelum.Pathfinder.Core.Exceptions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Dispatching;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Forgelum.Pathfinder.WinUI.Hosting;

public class WinUIHostedService<TApplication> : IHostedService, IDisposable
    where TApplication : Microsoft.UI.Xaml.Application, new()
{
    private readonly IHostApplicationLifetime _hostApplicationLifetime;
    private readonly INavigationManager _navigationManager;
    private readonly IPointMap _points;
    private readonly ILogger _logger;

    public WinUIHostedService(
        IHostApplicationLifetime hostApplicationLifetime,
        INavigationManager navigationManager,
        IPointMap points,
        ILogger<WinUIHostedService<TApplication>> logger)
    {
        _hostApplicationLifetime = hostApplicationLifetime;
        _navigationManager = navigationManager;
        _points = points;
        _logger = logger;
    }

    public void Dispose() {  }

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
		Microsoft.UI.Xaml.Application.Start((p) => {
            try
            {
                var context = new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread());
                SynchronizationContext.SetSynchronizationContext(context);
                var app = new TApplication();
                app.UnhandledException += App_UnhandledException;

                IPoint? endpoint = _points.FirstOrDefault(s => s.Options.IsStrartupPoint);
                if (endpoint is null)
                    throw new PointNotFoundException("Не найден маршрут для первичной навигации.");

                _navigationManager.NavigateTo(endpoint.ViewModelType, default);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка на этапе включения приложения.");

                throw;
            }
        });

        _hostApplicationLifetime.StopApplication();
    }

    private void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        _logger.LogWarning(e.Exception, "Возникло необработанное исключение.");
    }
}