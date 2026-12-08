using Desktop.Resources;
using Desktop.Services;
using Desktop.ViewModels.Pages;
using Wpf.Ui.Abstractions.Controls;

namespace Desktop.Views.Pages
{
    public partial class DevicesPage : INavigableView<DevicesViewModel>
    {
        public DevicesViewModel ViewModel { get; }
        public ClientsCentral CentralViewModel { get; } 
        public LocalIpService LocalIpService { get; }

        public ServiceSettings ServiceSettings { get; }

        public DevicesPage(DevicesViewModel viewModel, ClientsCentral centralViewModel, LocalIpService localIpService, ServiceSettings serviceSettings)
        {
            ViewModel = viewModel;
            CentralViewModel = centralViewModel;
            LocalIpService = localIpService;
            ServiceSettings = serviceSettings;

            DataContext = this;
            InitializeComponent();
        }
    }
}
