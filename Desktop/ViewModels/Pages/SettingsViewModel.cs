using Desktop.Views.Pages;
using Wpf.Ui.Abstractions.Controls;
using Wpf.Ui.Appearance;
using Desktop.Resources;

namespace Desktop.ViewModels.Pages
{
    public partial class SettingsViewModel : ObservableObject, INavigationAware
    {
        [ObservableProperty]
        public partial int PollingRate { get; set; }

        [ObservableProperty]
        public partial ushort Port { get; set; }

        [ObservableProperty]
        public partial string DisplayName { get; set; }

        [ObservableProperty]
        public partial string CommunityApi { get; set; }

        [ObservableProperty]
        public partial ApplicationTheme CurrentTheme { get; set; } = ApplicationTheme.Unknown;

        private readonly ServiceSettings _serviceSettings;

        public SettingsViewModel(ServiceSettings serviceSettings)
        {
            _serviceSettings = serviceSettings;
            PopulateViewModel();
        }

        public Task OnNavigatedToAsync()
        {
            PopulateViewModel();
            return Task.CompletedTask;
        }

        private void PopulateViewModel()
        {
            CurrentTheme = ApplicationThemeManager.GetAppTheme();
            PollingRate = _serviceSettings.PollingRate;
            Port = _serviceSettings.Port;
            DisplayName =  Environment.MachineName;
            CommunityApi = _serviceSettings.CommunityApi?.ToString() ?? "";
        }

        public Task OnNavigatedFromAsync() => Task.CompletedTask;

        [RelayCommand]
        public void SaveSettings()
        {
            _serviceSettings.DisplayName = string.IsNullOrWhiteSpace(DisplayName) ? Environment.MachineName : DisplayName;

            if (Uri.TryCreate(CommunityApi,UriKind.Absolute,out Uri? uri))
                _serviceSettings.CommunityApi = uri;
            _serviceSettings.PollingRate = PollingRate;
            _serviceSettings.Port = Port;
            _serviceSettings.SaveAndNotify();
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
    }
}
