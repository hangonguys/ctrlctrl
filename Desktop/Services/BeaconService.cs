using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;
using Desktop.Models;
using Microsoft.Extensions.Hosting;
using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text;
namespace Desktop.Services
{
    internal class BeaconService : IHostedService, IRecipient<LocalIpMessage>, IRecipient<ServiceRestartMessage>, IDisposable
    {
        private static readonly IPEndPoint Group = new(IPAddress.Parse("224.3.29.115"), 45783);

        private readonly SemaphoreSlim _gate = new(1, 1);
        private UdpClient? _lighthouse;
        private CancellationTokenSource? _cts;
        private Task? _loop;
        private bool _stopped;

        private readonly ServiceSettings _serviceSettings;
        private readonly ServicesActivation _servicesActivation;

        public BeaconService(ServiceSettings serviceSettings, ServicesActivation servicesActivation, IMessenger messenger)
        {
            _serviceSettings = serviceSettings;
            _servicesActivation = servicesActivation;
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
            UdpClient lighthouse = new();

            try
            {
                lighthouse.ExclusiveAddressUse = false;
                lighthouse.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                lighthouse.Client.Bind(new IPEndPoint(IPAddress.Any, Group.Port));

                lighthouse.JoinMulticastGroup(Group.Address, IPAddress.Any);
                lighthouse.Connect(Group);
            }
            catch
            {
                lighthouse.Dispose();
                throw;
            }

            var cts = new CancellationTokenSource();
            _lighthouse = lighthouse;
            _cts = cts;
            _loop = Task.Run(() => ReceiveLoopAsync(lighthouse, cts.Token));
        }

        private async Task StopCoreAsync()
        {
            var client = _lighthouse;
            var cts = _cts;
            var loop = _loop;
            _lighthouse = null; _cts = null; _loop = null;

            cts?.Cancel();
            client?.Dispose();
            if (loop != null)
            {
                try { await loop; } catch { /* cam dung vao */ }
            }
            cts?.Dispose();
        }

        private byte[] MakeBeacon()
        {
            const int headerLength = 3;
            int nameLength = Encoding.UTF8.GetByteCount(_serviceSettings.DisplayName);

            var reply = new byte[headerLength + nameLength];
            reply[0] = 1;
            BinaryPrimitives.WriteUInt16BigEndian(reply.AsSpan(1), _serviceSettings.Port);
            Encoding.UTF8.GetBytes(_serviceSettings.DisplayName, reply.AsSpan(headerLength));

            return reply;
        }

        private async Task ReceiveLoopAsync(UdpClient client, CancellationToken ct)
        {
            byte[] beacon = MakeBeacon();

            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(1000));

            while (await timer.WaitForNextTickAsync(ct).ConfigureAwait(false))
            {
                if (!_servicesActivation.BeaconDiscoverable)
                    continue;
                try
                {
                    await client.SendAsync(beacon, ct);
                }
                catch (OperationCanceledException) { break; }
                catch (ObjectDisposedException) { break; }
                catch (SocketException)
                {
                    if (ct.IsCancellationRequested) break;
                }
            }
        }

        public void Dispose() => _gate.Dispose();
    }
}