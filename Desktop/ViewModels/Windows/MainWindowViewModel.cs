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
        public partial string ApplicationTitle { get; private set; } = "Ctrlctrl";

        [ObservableProperty]
        public partial bool IsPaneOpen { get; private set; } = true;

        [ObservableProperty]
        public partial ObservableCollection<object> MenuItems { get; private set; } = [
            new NavigationViewItem()
            {   
                Content = "Home",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Home24 },
                TargetPageType = typeof(Views.Pages.DashboardPage)
            },
            new NavigationViewItem()
            {
                Content = "Devices",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Phone12 },
                TargetPageType = typeof(Views.Pages.DevicesPage)
            },
            new NavigationViewItem()
            {
                Content = "Profiles",
                Icon = new SymbolIcon { Symbol = SymbolRegular.SlideLayout20 },
                TargetPageType = typeof(Views.Pages.ProfilesPage)
            },
        ];

        [ObservableProperty]
        public partial ObservableCollection<object> FooterMenuItems { get; private set; } = [
            new NavigationViewItem()
            {
                Content = "Settings",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Settings24 },
                TargetPageType = typeof(Views.Pages.SettingsPage)
            }
        ];

        [RelayCommand]
        public void OnSizeChanged(SizeChangedEventArgs ev)
        {
            if (!ev.WidthChanged) return;
            if ((ev.NewSize.Width >= 1024) != IsPaneOpen)
                IsPaneOpen = ev.NewSize.Width >= 1024;
        }

        [RelayCommand]
        public static void OnOpen() { 
            Application.Current.MainWindow?.Show();
        }

        [RelayCommand]
        public void OnOpenDevices()
        {
            var navigationWindow = (INavigationWindow)serviceProvider.GetService(typeof(INavigationWindow))!;
            navigationWindow.Navigate(typeof(Views.Pages.DevicesPage));

            Application.Current.MainWindow?.Show();
        }

        [RelayCommand]
        public static void OnRestartServer()
        {
            WeakReferenceMessenger.Default.Send(new ServiceRestartMessage());
        }

        [RelayCommand]
        public void OnOpenSettings()
        {
            var navigationWindow = (INavigationWindow)serviceProvider.GetService(typeof(INavigationWindow))!;
            navigationWindow.Navigate(typeof(Views.Pages.SettingsPage));

            Application.Current.MainWindow?.Show();
        }

        [RelayCommand]
        public static void OnExit()
        {
            Application.Current.Shutdown();
        }
    }
}
