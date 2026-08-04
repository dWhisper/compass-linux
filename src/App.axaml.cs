using Autofac;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using COMPASS.Interfaces;
using COMPASS.Models.Enums;
using COMPASS.Services;
using COMPASS.Views;
using System;
using System.IO;

namespace COMPASS
{
    public partial class App : Application
    {
        public App()
        {
            try
            {
                if (!Directory.Exists(EnvironmentVarsService.CompassDataPath))
                {
                    Directory.CreateDirectory(EnvironmentVarsService.CompassDataPath);
                }
            }
            catch (Exception)
            {
                //Cannot show notification here because app needs to finish its constructor before any UI can be shown,
                //Cannot log either because the log file is located in the CompassDataPath directory
            }
        }

        public override void Initialize() => AvaloniaXamlLoader.Load(this);

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var mainWindow = new MainWindow();
                desktop.MainWindow = mainWindow;
                MainWindow = mainWindow;
            }

            base.OnFrameworkInitializationCompleted();
        }

        // Lets static services (e.g. IOService's StorageProvider-based pickers) reach a TopLevel
        // without every ViewModel needing a Window reference passed through.
        public static Avalonia.Controls.Window? MainWindow { get; private set; }

        private static IContainer? _container;

        public static IContainer Container
        {
            get
            {
                if (_container is null)
                {
                    //init the container
                    var builder = new ContainerBuilder();

                    builder.RegisterType<ApplicationDispatcher>().As<IDispatcher>();
                    // TODO Phase 3: replace with a real Avalonia-based INotificationService once NotificationWindow is ported
                    builder.RegisterType<NoOpNotificationService>().Keyed<INotificationService>(NotificationDisplayType.Windowed);
                    builder.RegisterType<NoOpNotificationService>().Keyed<INotificationService>(NotificationDisplayType.Toast);

                    _container = builder.Build();
                }
                return _container;
            }
            set => _container = value;
        }

        private static IDispatcher? _dispatcher;
        public static IDispatcher SafeDispatcher => _dispatcher ??= Container.Resolve<IDispatcher>();
    }
}
