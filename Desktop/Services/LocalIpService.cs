using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers.Messages;
using Microsoft.Extensions.Hosting;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace Desktop.Services
{
    public partial class LocalIpService(IMessenger messenger) : ObservableObject, IHostedService
    {
        [ObservableProperty]
        public partial IPAddress? LocalEndpoint { get; private set; }

        private IPAddress? _lastAddress;
        private bool _hasSent;

        public Task StartAsync(CancellationToken ct)
        {
            NetworkChange.NetworkAddressChanged += OnNetworkAddressChanged;
            PublishLocalIp();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken ct)
        {
            NetworkChange.NetworkAddressChanged -= OnNetworkAddressChanged;
            return Task.CompletedTask;
        }

        private void OnNetworkAddressChanged(object? sender, EventArgs e) => PublishLocalIp();

        private void PublishLocalIp()
        {
            IPAddress? address = GetLocalIp();

            if (_hasSent && Equals(address, _lastAddress))
            {
                return;
            }

            _hasSent = true;
            _lastAddress = address;

            LocalEndpoint = address;
            messenger.Send(new LocalIpMessage(address));
        }

        private static IPAddress? GetLocalIp()
        {
            IPAddress? address;
            try
            {
                using Socket socket = new(AddressFamily.InterNetwork, SocketType.Dgram, 0);
                socket.Connect("1.1.1.1", 65530);
                address = (socket.LocalEndPoint as IPEndPoint)?.Address;
            }
            catch (SocketException)
            {
                address = FallbackGetLocalIp();
            }

            return address;
        }

        public static IPAddress? FallbackGetLocalIp()
        {
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up ||
                    ni.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                    ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;

                var props = ni.GetIPProperties();

                bool hasGateway = props.GatewayAddresses
                    .Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork &&
                              !g.Address.Equals(IPAddress.Any));

                if (!hasGateway) continue;

                var ip = props.UnicastAddresses
                    .FirstOrDefault(u => u.Address.AddressFamily == AddressFamily.InterNetwork);

                if (ip != null) return ip.Address;
            }
            return null;
        }
    }
}