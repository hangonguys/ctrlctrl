using Desktop.ViewModels.Pages;
using Wpf.Ui.Abstractions.Controls;

namespace Desktop.Views.Pages
{
    public partial class SettingsPage : INavigableView<SettingsViewModel>
    {
        public SettingsViewModel ViewModel { get; }

        public SettingsPage(SettingsViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = this;

            InitializeComponent();
            ViewModel.SnackbarService.SetSnackbarPresenter(SnackbarPresenter);
        }
    }
}
