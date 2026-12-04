using Desktop.Services;
using Desktop.ViewModels.Pages;
using Wpf.Ui.Abstractions.Controls;

namespace Desktop.Views.Pages
{
    public partial class DashboardPage : INavigableView<DashboardViewModel>
    {
        public DashboardViewModel ViewModel { get; }
        public ClientsCentral CentralViewModel { get; }

        public DashboardPage(DashboardViewModel viewModel, ClientsCentral centralViewModel)
        {
            CentralViewModel = centralViewModel;
            ViewModel = viewModel;
            DataContext = this;

            InitializeComponent();
        }
    }
}
