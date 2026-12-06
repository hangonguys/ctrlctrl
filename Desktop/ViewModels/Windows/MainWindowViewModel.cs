using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace Desktop.ViewModels.Windows
{
    public partial class MainWindowViewModel(IServiceProvider serviceProvider) : ObservableObject
    {
        [ObservableProperty]
        private string _applicationTitle = "Ctrlctrl";

        [ObservableProperty]
        private ObservableCollection<object> _menuItems = [
            new NavigationViewItem()
            {
                Content = "Home",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Home24 },
                TargetPageType = typeof(Views.Pages.DashboardPage)
            },
            new NavigationViewItem()
            {
                Content = "List Connection",
                Icon = new SymbolIcon { Symbol = SymbolRegular.PlugConnected20 },
                TargetPageType = typeof(Views.Pages.Devices)
            },
        ];

        [ObservableProperty]
        private ObservableCollection<object> _footerMenuItems = [
            new NavigationViewItem()
            {
                Content = "Settings",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Settings24 },
                TargetPageType = typeof(Views.Pages.SettingsPage)
            }
        ];

        [RelayCommand]
        public static void Open() { 
            Application.Current.MainWindow?.Show();
        }

        [RelayCommand]
        public static void RestartServer()
        {
            WeakReferenceMessenger.Default.Send(new ServiceRestartMessage());
        }

        [RelayCommand]
        public void OpenSettings()
        {
            var navigationWindow = (INavigationWindow)serviceProvider.GetService(typeof(INavigationWindow))!;
            navigationWindow.Navigate(typeof(Views.Pages.SettingsPage));

            Application.Current.MainWindow?.Show();
        }

        [RelayCommand]
        public static void Exit()
        {
            Application.Current.Shutdown();
        }
    }
}
