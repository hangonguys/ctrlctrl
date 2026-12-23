using Desktop.Helpers;
using Desktop.Models;
using Desktop.Views.Windows;
using Microsoft.Extensions.Hosting;
using System.ComponentModel;
using Wpf.Ui;
using Wpf.Ui.Appearance;

namespace Desktop.Services
{
    public class ApplicationHostService(IServiceProvider serviceProvider, ServiceSettings serviceSettings) : IHostedService
    {
        private INavigationWindow? _mainWindow;
        private ThemeOption? _themeCache;

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            serviceSettings.PropertyChanged += OnSettingsPropertyChanged;
            await HandleActivationAsync();
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            serviceSettings.PropertyChanged -= OnSettingsPropertyChanged;
            await Task.CompletedTask;
        }

        private void OnSettingsPropertyChanged(object? _1, PropertyChangedEventArgs _2) => ResyncTheme();

        private void ResyncTheme() => Application.Current.Dispatcher.Invoke(() =>
        {
            if (_mainWindow is not Window window)
                return;

            if (_themeCache == serviceSettings.Appearance)
                return;

            switch (serviceSettings.Appearance)
            {
                case ThemeOption.System:
                    ApplicationThemeManager.ApplySystemTheme();
                    SystemThemeWatcher.Watch(window);
                    break;
                case ThemeOption.Light:
                    if (window.IsLoaded)
                        SystemThemeWatcher.UnWatch(window);
                    ApplicationThemeManager.Apply(ApplicationTheme.Light);
                    break;
                case ThemeOption.Dark:
                    if (window.IsLoaded)
                        SystemThemeWatcher.UnWatch(window);
                    ApplicationThemeManager.Apply(ApplicationTheme.Dark);
                    break;
            }

            _themeCache = serviceSettings.Appearance;
        });

        private async Task HandleActivationAsync()
        {
            await Application.Current.Dispatcher.InvokeAsync(async () =>
            {
                if (!Application.Current.Windows.OfType<MainWindow>().Any())
                {
                    _mainWindow = (INavigationWindow)serviceProvider.GetService(typeof(INavigationWindow))!;

                    ResyncTheme();
                    _mainWindow.ShowWindow();
                    _mainWindow.Navigate(typeof(Views.Pages.DashboardPage));
                }
            });
        }
    }
}
