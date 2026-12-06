using Desktop.Services;
using Desktop.ViewModels.Pages;
using Wpf.Ui.Abstractions.Controls;

namespace Desktop.Views.Pages
{
    public partial class Devices : INavigableView<DevicesViewModel>
    {
        public DevicesViewModel ViewModel { get; }
        public ClientsCentral CentralViewModel { get; }

        public Devices(DevicesViewModel viewModel, ClientsCentral centralViewModel)
        {
            ViewModel = viewModel;
            CentralViewModel = centralViewModel;

            DataContext = this;
            InitializeComponent();
        }
    }
}
