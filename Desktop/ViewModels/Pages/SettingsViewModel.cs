using Desktop.Models;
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
        public partial ThemeOption Appearence { get; set; }

        private readonly ServiceSettings _serviceSettings;

        public ISnackbarService SnackbarService { get; } = new SnackbarService();

#pragma warning disable CS9264
        public SettingsViewModel(ServiceSettings serviceSettings)
#pragma warning restore CS9264
        {
            _serviceSettings = serviceSettings;
            PopulateViewModel();
        }

        public Task OnNavigatedToAsync()
        {
            PopulateViewModel();
            return Task.CompletedTask;
        }
        public Task OnNavigatedFromAsync() => Task.CompletedTask;

        private void PopulateViewModel()
        {
            Appearence = (ThemeOption)_serviceSettings.Appearence;
            PollingRate = _serviceSettings.PollingRate;
            Port = _serviceSettings.Port;
            DisplayName = _serviceSettings.DisplayName;
            CommunityApi = _serviceSettings.CommunityApi.ToString();

            CanApply = false;
        }

        partial void OnPollingRateChanged(int value) => CanApply = true;
        partial void OnPortChanged(ushort value) => CanApply = true;
        partial void OnDisplayNameChanged(string value) => CanApply = true;
        partial void OnCommunityApiChanged(string value) => CanApply = true;


        [RelayCommand(CanExecute = nameof(CanApply))]
        public void SaveSettings()
        {
            var errors = new StringBuilder();
            int duration = 0;

            if (PollingRate < 125 || PollingRate > 1000)
            {
                errors.AppendLine("• Polling rate must be between 125 and 1000.");
                duration++;
            }

            if (Port < 1024 || Port > 65535)
            {
                errors.AppendLine("• Port must be between 1024 and 65535.");
                duration++;
            }

            if (string.IsNullOrWhiteSpace(DisplayName))
            {
                errors.AppendLine("• Display name can't be empty.");
                duration++;
            }

            if (Encoding.UTF8.GetByteCount(DisplayName) >= 255)
            {
                errors.AppendLine("• Display name is too heavy to transport >:3");
                duration++;
            }

            if (!Uri.TryCreate(CommunityApi, UriKind.Absolute, out Uri? communityApi))
            {
                errors.AppendLine("• Community API must be a valid URL.");
                duration++;
            }

            if (errors.Length > 0)
            {
                SnackbarService.Show(
                    "Invalid settings", errors.ToString().TrimEnd(), Wpf.Ui.Controls.ControlAppearance.Danger,
                    new Wpf.Ui.Controls.SymbolIcon(Wpf.Ui.Controls.SymbolRegular.ErrorCircle24), TimeSpan.FromSeconds(duration));
                return;
            }

            _serviceSettings.DisplayName = DisplayName;
            _serviceSettings.CommunityApi = communityApi!;
            _serviceSettings.PollingRate = PollingRate;
            _serviceSettings.Port = Port;
            _serviceSettings.Appearence = (ApplicationTheme)Appearence;
            _serviceSettings.SaveAndNotify();

            SnackbarService.Show(
                "Settings applied", "Your changes have been saved.", Wpf.Ui.Controls.ControlAppearance.Success,
                new Wpf.Ui.Controls.SymbolIcon(Wpf.Ui.Controls.SymbolRegular.CheckmarkCircle24), TimeSpan.FromSeconds(3));

            PopulateViewModel();
        }

        public enum ThemeOption
        {
            System = ApplicationTheme.Unknown, 
            Dark = ApplicationTheme.Dark, 
            Light = ApplicationTheme.Light 
        }

        [RelayCommand]
        private void OnChangeTheme(string parameter)
        {
            switch (parameter)
            {
                case "theme_light":
                    if (Appearence == ThemeOption.Light)
                        break;

                    ApplicationThemeManager.Apply(ApplicationTheme.Light);
                    Appearence = ThemeOption.Light;

                    break;
                case "theme_dark":
                    if (Appearence == ThemeOption.Dark)
                        return;
                    ApplicationThemeManager.Apply(ApplicationTheme.Dark);
                    Appearence = ThemeOption.Dark;

                    break;

                default:
                    if (Appearence == ThemeOption.System)
                        return;

                    ApplicationThemeManager.ApplySystemTheme();
                    Appearence = ThemeOption.System;
                    break;

            }
            _serviceSettings.Save();
        }
    }
}
