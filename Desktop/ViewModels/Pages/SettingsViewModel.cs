using Desktop.Views.Pages;
using Wpf.Ui.Abstractions.Controls;
using Wpf.Ui.Appearance;
using Desktop.Resources;

namespace Desktop.ViewModels.Pages
{
    public partial class SettingsViewModel : ObservableObject, INavigationAware
    {
        private readonly ServiceSettings _serviceSettings;

        public SettingsViewModel(ServiceSettings serviceSettings)
        {
            _serviceSettings = serviceSettings;
        }
        private bool _isInitialized = false;

        [ObservableProperty]
        private string _appVersion = String.Empty;

        [ObservableProperty]
        private ApplicationTheme _currentTheme = ApplicationTheme.Unknown;

        public Task OnNavigatedToAsync()
        {
            if (!_isInitialized)
                InitializeViewModel();

            return Task.CompletedTask;
        }

        public Task OnNavigatedFromAsync() => Task.CompletedTask;

        private void InitializeViewModel()
        {
            CurrentTheme = ApplicationThemeManager.GetAppTheme();
            AppVersion = $"UiDesktopApp1 - {GetAssemblyVersion()}";

            _isInitialized = true;
        }

        private string GetAssemblyVersion()
        {
            return System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString()
                ?? String.Empty;
        }

        [RelayCommand]
        private void OnChangeTheme(string parameter)
        {
            switch (parameter)
            {
                case "theme_light":
                    if (CurrentTheme == ApplicationTheme.Light)
                        break;

                    ApplicationThemeManager.Apply(ApplicationTheme.Light);
                    CurrentTheme = ApplicationTheme.Light;

                    break;

                default:
                    if (CurrentTheme == ApplicationTheme.Dark)
                        break;

                    ApplicationThemeManager.Apply(ApplicationTheme.Dark);
                    CurrentTheme = ApplicationTheme.Dark;

                    break;
            }
        }

        [ObservableProperty]
        private string _PollingRate;

        [ObservableProperty]
        private string _Port;

        [RelayCommand]
        public void SaveSettings()
        {
            if (int.TryParse(_PollingRate,out int pollingRate))
            {
                _serviceSettings.PollingRate = pollingRate;
                _serviceSettings.SaveAndNotify();
            }

            if (ushort.TryParse(_Port, out ushort port))
            {
                _serviceSettings.Port = port;
                _serviceSettings.SaveAndNotify();
            }

        }

    }
}
