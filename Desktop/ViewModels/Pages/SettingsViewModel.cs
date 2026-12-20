using Desktop.Models;
using Desktop.Views.Pages;
using System.Text;
using Wpf.Ui;
using Wpf.Ui.Abstractions.Controls;
using Wpf.Ui.Appearance;

namespace Desktop.ViewModels.Pages
{
    public partial class SettingsViewModel : ObservableObject, INavigationAware
    {
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SaveSettingsCommand))]
        public partial bool CanApply { get; set; } = false;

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

        public ISnackbarService SnackbarService { get; } = new SnackbarService();

        private bool _isPopulating;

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
            _isPopulating = true;
            try
            {
                CurrentTheme = ApplicationThemeManager.GetAppTheme();
                PollingRate = _serviceSettings.PollingRate;
                Port = _serviceSettings.Port;
                DisplayName = _serviceSettings.DisplayName;
                CommunityApi = _serviceSettings.CommunityApi?.ToString();
            }
            finally
            {
                _isPopulating = false;
                CanApply = false;
            }
        }

        private void ShowError(string title, string message)
        {
            SnackbarService.Show(title, message, Wpf.Ui.Controls.ControlAppearance.Danger,new Wpf.Ui.Controls.SymbolIcon(Wpf.Ui.Controls.SymbolRegular.ErrorCircle24), TimeSpan.FromSeconds(5));
        }

        private void CheckSettings()
        {
            if(_isPopulating) return;

            CanApply = PollingRate != _serviceSettings.PollingRate ||
                       Port != _serviceSettings.Port ||
                       DisplayName != _serviceSettings.DisplayName ||
                       CommunityApi != _serviceSettings.CommunityApi?.ToString();
        }

        partial void OnPollingRateChanged(int value) => CheckSettings();
        partial void OnPortChanged(ushort value) => CheckSettings();
        partial void OnDisplayNameChanged(string value) => CheckSettings();
        partial void OnCommunityApiChanged(string value) => CheckSettings();

        public Task OnNavigatedFromAsync() => Task.CompletedTask;

        [RelayCommand(CanExecute = nameof(CanApply))]
        public void SaveSettings()
        {
            if (_isPopulating) return;

            var errors = new StringBuilder();

            if (PollingRate < 125 || PollingRate > 1000)
            {
                errors.AppendLine("• Polling rate must be between 125 and 1000.");
            }

            if (Port < 1024 || Port > 65535)
            {
                errors.AppendLine("• Port must be between 1024 and 65535.");
            }

            if (string.IsNullOrWhiteSpace(DisplayName) || Encoding.UTF8.GetByteCount(DisplayName) >= 255)
            {
                errors.AppendLine("• Display name must be between 1 and 255 characters.");
            }

            if (!Uri.TryCreate(CommunityApi, UriKind.Absolute, out _))
            {

                errors.AppendLine("• Community API must be a valid URL.");
            }

            if (errors.Length > 0)
            {
                ShowError("Invalid settings", errors.ToString().TrimEnd());
                return;
            }

            if (CanApply == true)
            {
                _serviceSettings.DisplayName = DisplayName;

                if (Uri.TryCreate(CommunityApi, UriKind.Absolute, out Uri? uri))
                    _serviceSettings.CommunityApi = uri;
                else
                {
                    errors.AppendLine("some error occurred");
                    CanApply = false;
                    return;
                }
                _serviceSettings.PollingRate = PollingRate;
                _serviceSettings.Port = Port;
                _serviceSettings.SaveAndNotify();
                SnackbarService.Show("Settings applied","Your changes have been saved.",
                Wpf.Ui.Controls.ControlAppearance.Success,
                new Wpf.Ui.Controls.SymbolIcon(Wpf.Ui.Controls.SymbolRegular.CheckmarkCircle24),
                TimeSpan.FromSeconds(3));
                CanApply = false;
            }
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
