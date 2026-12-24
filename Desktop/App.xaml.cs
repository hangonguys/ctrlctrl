using CommunityToolkit.Mvvm.Messaging;
using Desktop.Models;
using Desktop.Services;
using Desktop.ViewModels.Pages;
using Desktop.ViewModels.Windows;
using Desktop.Views.Pages;
using Desktop.Views.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nefarius.ViGEm.Client;
using System.Diagnostics;
using System.IO;
using System.Windows.Threading;
using Wpf.Ui;
using Wpf.Ui.DependencyInjection;

namespace Desktop
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App
    {
        // The.NET Generic Host provides dependency injection, configuration, logging, and other services.
        // https://docs.microsoft.com/dotnet/core/extensions/generic-host
        // https://docs.microsoft.com/dotnet/core/extensions/dependency-injection
        // https://docs.microsoft.com/dotnet/core/extensions/configuration
        // https://docs.microsoft.com/dotnet/core/extensions/logging
        private static readonly IHost _host = Host
            .CreateDefaultBuilder()
            .ConfigureAppConfiguration(c => { c.SetBasePath(Path.GetDirectoryName(AppContext.BaseDirectory)); })
            .ConfigureServices((context, services) =>
            {
                services.AddNavigationViewPageProvider();

                // Messaging.
                services.AddSingleton<IMessenger>(WeakReferenceMessenger.Default);

                // Database.
                services.AddDbContextFactory<StoreContext>();

                // Service settings.
                services.AddSingleton(
                    provider => ServiceSettings.Load(provider.GetRequiredService<IMessenger>())
                );
                services.AddSingleton<ServicesActivation>();

                // Network change handler + Windows API hook.
                services.AddSingleton<LocalIpService>();
                services.AddHostedService(
                    provider => provider.GetRequiredService<LocalIpService>()
                );
                services.AddHostedService<WindowEventService>();

                // Controller + Clients store.
                services.AddSingleton<ViGEmClient>();
                services.AddSingleton<ClientsCentral>();
                services.AddHostedService(
                    provider => provider.GetRequiredService<ClientsCentral>()
                );

                // Network services.
                services.AddHostedService<TcpGatewayService>();
                services.AddHostedService<UdpJoystickService>();
                services.AddHostedService<BeaconService>();

                services.AddSingleton<QrGeneration>();
                services.AddHostedService<ApplicationHostService>();

                // Content dialog
                services.AddSingleton<IContentDialogService, ContentDialogService>();

                // Theme manipulation
                services.AddSingleton<IThemeService, ThemeService>();

                // TaskBar manipulation
                services.AddSingleton<ITaskBarService, TaskBarService>();

                // Service containing navigation, same as INavigationWindow... but without window
                services.AddSingleton<INavigationService, NavigationService>();

                // Main window with navigation
                services.AddSingleton<INavigationWindow, MainWindow>();
                services.AddSingleton<MainWindowViewModel>();

                services.AddSingleton<DashboardPage>();
                services.AddSingleton<DashboardViewModel>();

                services.AddSingleton<DevicesPage>();
                services.AddSingleton<DevicesViewModel>();

                services.AddSingleton<ProfilesPage>();
                services.AddSingleton<ProfilesViewModel>();

                services.AddSingleton<ProfileEditorPage>();
                services.AddSingleton<ProfileEditorViewModel>();

                services.AddSingleton<SettingsPage>();
                services.AddSingleton<SettingsViewModel>();
            }).Build();

        /// <summary>
        /// Gets services.
        /// </summary>
        public static IServiceProvider Services
        {
            get { return _host.Services; }
        }

        /// <summary>
        /// Occurs when the application is loading.
        /// </summary>
        private async void OnStartup(object sender, StartupEventArgs e)
        {
            // Avoid any other instance of the same 
            bool alreadyRunning = Process.GetProcessesByName(
                Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly()!.Location)
            ).Length > 1;

            if (alreadyRunning)
            {
                Shutdown();
                return;
            }

            // Create the application data folder if it doesn't exist
            Directory.CreateDirectory(
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ctrlctrl")
            );

            // Ensure database is available
            var contextFactory = Services.GetRequiredService<IDbContextFactory<StoreContext>>();
            using (var context = await contextFactory.CreateDbContextAsync())
            {
#if DEBUG
                await context.Database.EnsureDeletedAsync();
#endif
                await context.Database.EnsureCreatedAsync();
            }

            await _host.StartAsync();
        }

        /// <summary>
        /// Occurs when the application is closing.
        /// </summary>
        private async void OnExit(object sender, ExitEventArgs e)
        {
            await _host.StopAsync();

            var contextFactory = Services.GetRequiredService<IDbContextFactory<StoreContext>>();
            using (var context = await contextFactory.CreateDbContextAsync())
            {
                await context.SaveChangesAsync();
            }

            _host.Dispose();
        }

        /// <summary>
        /// Occurs when an exception is thrown by an application but not handled.
        /// </summary>
        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            // For more info see https://docs.microsoft.com/en-us/dotnet/api/system.windows.application.dispatcherunhandledexception?view=windowsdesktop-6.0
        }
    }
}
