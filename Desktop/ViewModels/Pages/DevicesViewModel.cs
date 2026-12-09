using Desktop.Models;
using Desktop.Services;
using System.Collections.Specialized;
using System.Net;
using System.Windows.Data;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace Desktop.ViewModels.Pages
{
    public partial class DevicesViewModel : ObservableObject
    {
        public int ClientsCount => _clientsCentral.ObservableClients.Count;

        private readonly ServicesActivation _servicesActivation;
        private readonly ClientsCentral _clientsCentral;
        private readonly QrGeneration _qrGeneration;

        private readonly IContentDialogService _contentDialogService;

        public DevicesViewModel(
            ServicesActivation servicesActivation,
            ClientsCentral clientsCentral,
            QrGeneration qrGeneration,
            IContentDialogService contentDialogService)
        {
            _servicesActivation = servicesActivation;
            _clientsCentral = clientsCentral;
            _qrGeneration = qrGeneration;
            _contentDialogService = contentDialogService;

            ((INotifyCollectionChanged)clientsCentral.ObservableClients).CollectionChanged +=
                (_, _) => OnPropertyChanged(nameof(ClientsCount));
        }

        [RelayCommand]
        private async Task OnJoinableToggle(bool value)
        {
            _servicesActivation.ClientsJoinable = value;
        }

        [RelayCommand]
        private async Task OnDiscoverableToggle(bool value)
        {
            _servicesActivation.BeaconDiscoverable = value;
        }

        [RelayCommand]
        private async Task OnKickDevice(IPEndPoint endpoint)
        {
            _clientsCentral.RemoveClient(endpoint);
        }

        [RelayCommand]
        private async Task OnShowDialog()
        {
            var image = new Image()
            {
                Width = 256,
                Height = 256,
                Stretch = System.Windows.Media.Stretch.Uniform,
            };
            image.SetBinding(Image.SourceProperty, new Binding(nameof(_qrGeneration.QrImage))
            {
                Source = _qrGeneration,
                Mode = BindingMode.OneWay,
            });

            var dialog = new ContentDialog(_contentDialogService.GetDialogHostEx())
            {
                Title = "QR Code",
                Content = new System.Windows.Controls.Border
                {
                    Margin = new Thickness(left: 12, top: 0, right: 0, bottom: 0),
                    Child = image,
                },
                CloseButtonText = "Close",
            };

            await dialog.ShowAsync();
        }
    }
}
