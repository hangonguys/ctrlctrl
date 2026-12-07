using Desktop.Services;
using System.Collections.Specialized;

namespace Desktop.ViewModels.Pages
{
    public partial class DevicesViewModel : ObservableObject
    {
        private readonly ClientsCentral _clientsCentral;
        public int ClientsCount => _clientsCentral.ObservableClients.Count;

        public DevicesViewModel(ClientsCentral clientsCentral)
        {
            _clientsCentral = clientsCentral;

            ((INotifyCollectionChanged)clientsCentral.ObservableClients).CollectionChanged +=
                (_, _) => OnPropertyChanged(nameof(ClientsCount));
        }
    }
}
