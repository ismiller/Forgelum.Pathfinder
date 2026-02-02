#if DISABLE_XAML_GENERATED_MAIN

using Forgelum.MonkeyTask.Presentation.Presentation;
using Forgelum.Pathfinder.Wpf.Hosting;
using Forgelum.Pathfinder.Wpf.Extensions;
using Microsoft.Extensions.Hosting;

namespace Forgelum.Pathfinder.Wpf.Example;

public static class Program
{

#if DEBUG
    public const bool IsDebugMode = true;
#else
    public const bool IsDebugMode = false;
#endif

    [STAThread]
    static async Task Main(string[] args)
    {
        IHostBuilder builder = Host
            .CreateDefaultBuilder(args)
            .UseWpfApp<App>()
            .ConfigureRoutes(routeMapBuilder =>
            {
                routeMapBuilder.InWindow(o =>
                    {
                        o.ExtendsContentIntoTitleBar = false;
                        o.Height = 800;
                        o.Width = 1500;
                        o.MinHeight = 600;
                        o.MinWidth = 1100;
                        o.Title = "Pathfinder Example";
                    })
                        .AttachSchemeToRoot(binder =>
                        {
                            binder
                                .AddPoint()
                                    .AsStartup()
                                    .SetView(typeof(ShelView))
                                    .SetViewModel(typeof(ShelPresenter), registrar => registrar.AsSingleton());
                        });

                routeMapBuilder.InWindow(o =>
                    {
                        o.ExtendsContentIntoTitleBar = false;
                        o.Height = 200;
                        o.Width = 500;
                        o.MinWidth = 500;
                        o.MinHeight = 200;
                        o.DisableResize = true;
                        o.Title = "Pathfinder Example (Child Window)";
                    })
                    .AttachSchemeToRoot(binder =>
                    {
                        binder
                            .AddPoint()
                                .SetView(typeof(ChildView))
                                .SetViewModel(typeof(ChildPresenter), registrar => registrar.AsSingleton());
                    });


            });

        IHost host = builder.Build();

        host.Run();
    }
}

#endif
