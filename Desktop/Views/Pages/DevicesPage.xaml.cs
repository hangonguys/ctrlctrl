using Desktop.Models;
using Desktop.Services;
using Desktop.ViewModels.Pages;
using Wpf.Ui.Abstractions.Controls;

namespace Desktop.Views.Pages
{
    public partial class DevicesPage : INavigableView<DevicesViewModel>
    {
        public DevicesViewModel ViewModel { get; }
        public ServicesActivation ServicesActivation { get; }
        public ClientsCentral CentralViewModel { get; } 
        public LocalIpService LocalIpService { get; }

        public ServiceSettings ServiceSettings { get; }

        public DevicesPage(
            DevicesViewModel viewModel,
            ServicesActivation servicesActivation,
            ClientsCentral centralViewModel,
            LocalIpService localIpService,
            ServiceSettings serviceSettings)
        {
            ViewModel = viewModel;
            ServicesActivation = servicesActivation;
            CentralViewModel = centralViewModel;
            LocalIpService = localIpService;
            ServiceSettings = serviceSettings;

            DataContext = this;
            InitializeComponent();
        }
    }
}
