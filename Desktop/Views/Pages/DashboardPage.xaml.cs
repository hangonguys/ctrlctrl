using Desktop.Resources;
using Desktop.Services;
using Desktop.ViewModels.Pages;
using Wpf.Ui.Abstractions.Controls;

namespace Desktop.Views.Pages
{
    public partial class DashboardPage : INavigableView<DashboardViewModel>
    {
        public DashboardViewModel ViewModel { get; }
        public ClientsCentral CentralViewModel { get; }
        public QrGeneration QrGenerationViewModel { get; }

        public DashboardPage(DashboardViewModel viewModel, ClientsCentral centralViewModel, QrGeneration qrGenerationViewModel)
        {
            CentralViewModel = centralViewModel;
            ViewModel = viewModel;
            QrGenerationViewModel = qrGenerationViewModel;
            DataContext = this;

            InitializeComponent();
        }
    }
}
