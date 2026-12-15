using Desktop.ViewModels.Pages;
using Wpf.Ui.Abstractions.Controls;

namespace Desktop.Views.Pages
{
    /// <summary>
    /// Interaction logic for ProfilesPage.xaml
    /// </summary>
    public partial class ProfilesPage : INavigableView<ProfilesViewModel>
    {
        public ProfilesViewModel ViewModel { get; }

        public ProfilesPage(ProfilesViewModel viewModel)
        {
            ViewModel = viewModel;

            DataContext = this;
            InitializeComponent();
        }
    }
}
