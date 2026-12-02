using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;
using Microsoft.Extensions.Hosting;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace Desktop.Services
{
    internal sealed class LocalIpService(IMessenger messenger) : IHostedService
    {
        private readonly Lock _lock = new();
        private IPAddress? _lastAddress;
        private bool _hasSent;

        public Task StartAsync(CancellationToken cancellationToken)
        {
            NetworkChange.NetworkAddressChanged += OnNetworkAddressChanged;
            PublishLocalIp();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            NetworkChange.NetworkAddressChanged -= OnNetworkAddressChanged;
            return Task.CompletedTask;
        }

        private void OnNetworkAddressChanged(object? sender, EventArgs e) => PublishLocalIp();

        private void PublishLocalIp()
        {
            lock (_lock)
            {
                IPAddress? address = GetLocalIp();

                if (_hasSent && Equals(address, _lastAddress))
                {
                    return;
                }

                _hasSent = true;
                _lastAddress = address;
                messenger.Send(new LocalIpMessage(address));
            }
        }

        private static IPAddress? GetLocalIp()
        {
            try
            {
                using Socket socket = new(AddressFamily.InterNetwork, SocketType.Dgram, 0);
                socket.Connect("1.1.1.1", 65530);
                return (socket.LocalEndPoint as IPEndPoint)?.Address;
            }
            catch (SocketException)
            {
                return null;
            }
        }
    }
}