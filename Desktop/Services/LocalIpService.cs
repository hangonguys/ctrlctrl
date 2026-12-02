using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

namespace Desktop.Services
{
    internal class LocalIpService(IMessenger messenger) : IHostedService
    {
        private readonly IMessenger _messenger = messenger;

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await LocalIpChangeEvent(cancellationToken);
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        private async Task LocalIpChangeEvent(CancellationToken cancellationToken)
        {
            NetworkChange.NetworkAddressChanged += (_, _) =>
            {
                MessageLocalIp();
            };
        }

        public void MessageLocalIp()
        {
            using Socket socket = new(AddressFamily.InterNetwork, SocketType.Dgram, 0);
            socket.Connect("1.1.1.1", 65530);
            if (socket.LocalEndPoint == null)
            {
                _messenger.Send(new LocalIpMessage(null));
                return;
            }

            if (socket.LocalEndPoint is not IPEndPoint endpoint)
            {
                _messenger.Send(new LocalIpMessage(null));
                return;
            }

            IPAddress address = endpoint.Address;
            _messenger.Send(new LocalIpMessage(address));
        }
    }
}
