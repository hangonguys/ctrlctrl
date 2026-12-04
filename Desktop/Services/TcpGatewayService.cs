using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;
using Desktop.Models;
using Desktop.Resources;
using Microsoft.Extensions.Hosting;
using Nefarius.ViGEm.Client;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;

namespace Desktop.Services
{
    internal class TcpGatewayService : IHostedService, IRecipient<LocalIpMessage>, IRecipient<ServiceRestartMessage>, IDisposable
    {
        private TcpListener? _listener;
        private readonly SemaphoreSlim _gate = new(1, 1);
        private CancellationTokenSource? _cts;
        private Task? _loop;
        private bool _stopped;

        private readonly ServiceSettings _serviceSettings;
        private readonly ViGEmClient _vigemClient;
        private readonly ClientsCentral _clientsCentral;

        public TcpGatewayService(ServiceSettings serviceSettings, ViGEmClient vigemClient, ClientsCentral clientsCentral, IMessenger messenger)
        {
            _serviceSettings = serviceSettings;
            _vigemClient = vigemClient;
            _clientsCentral = clientsCentral;

            messenger.RegisterAll(this);
        }

        public void Receive(LocalIpMessage message)
        {
            _ = RestartAsync();
        }

        public void Receive(ServiceRestartMessage message)
        {
            _ = RestartAsync();
        }

        public async Task StartAsync(CancellationToken ct)
        {
            await RestartAsync();
        }

        public async Task StopAsync(CancellationToken ct)
        {
            await _gate.WaitAsync(ct);
            try
            {
                _stopped = true;
                await StopCoreAsync();
            }
            finally { _gate.Release(); }
        }

        private async Task RestartAsync()
        {
            await _gate.WaitAsync();
            try
            {
                if (_stopped) return;
                await StopCoreAsync();
                StartCore();
            }
            catch (Exception ex) when (ex is SocketException or ObjectDisposedException)
            {
                // bad network.
            }
            finally { _gate.Release(); }
        }

        private void StartCore()
        {
            TcpListener listener = new(IPAddress.Any, _serviceSettings.Port);

            try
            {
                listener.ExclusiveAddressUse = false;
                listener.Server.NoDelay = true;
                listener.Start();
            }
            catch
            {
                listener.Dispose();
                throw;
            }

            CancellationTokenSource cts = new();
            _listener = listener;
            _cts = new CancellationTokenSource();
            _loop = Task.Run(() => ReceiveLoopAsync(listener, cts.Token));
        }

        private async Task StopCoreAsync()
        {
            var listener = _listener;
            var cts = _cts;
            var loop = _loop;
            _listener = null; _cts = null; _loop = null;

            cts?.Cancel();
            listener?.Stop();
            listener?.Dispose();
            if (loop != null)
            {
                try { await loop; } catch { /* cam dung vao */ }
            }
            cts?.Dispose();
        }

        private async Task ReceiveLoopAsync(TcpListener listener, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                var connection = await listener.AcceptTcpClientAsync(ct);
                connection.Client.NoDelay = true;
                connection.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);

                connection.Client.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveTime, 2);
                connection.Client.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveInterval, 2);
                connection.Client.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveRetryCount, 3);

                ClientHandler client = new(_vigemClient, connection);

                _clientsCentral.AddClient(client);
            }
        }

        public void Dispose() => _gate.Dispose();
    }
}
