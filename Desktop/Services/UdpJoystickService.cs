using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;
using Desktop.Models;
using Desktop.Resources;
using Microsoft.Extensions.Hosting;
using Nefarius.ViGEm.Client;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System.Buffers.Binary;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;

namespace Desktop.Services
{
    internal class UdpJoystickService : IHostedService, IRecipient<LocalIpMessage>, IRecipient<ServiceRestartMessage>, IDisposable
    {
        private UdpClient? _joystickListener;
        private readonly SemaphoreSlim _gate = new(1, 1);
        private CancellationTokenSource? _cts;
        private Task? _loop;
        private bool _stopped;

        private readonly ServiceSettings _serviceSettings;
        private readonly ClientsCentral _clientsCentral;

        public UdpJoystickService(ServiceSettings serviceSettings, ClientsCentral clientsCentral, IMessenger messenger)
        {
            _serviceSettings = serviceSettings;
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
            UdpClient listener = new();

            try
            {
                listener.ExclusiveAddressUse = false;
                listener.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                listener.Client.Bind(new IPEndPoint(IPAddress.Any, _serviceSettings.Port));
            }
            catch
            {
                listener.Dispose();
                throw;
            }

            CancellationTokenSource cts = new();
            _joystickListener = listener;
            _cts = new CancellationTokenSource();
            _loop = Task.Run(() => ReceiveLoopAsync(listener, cts.Token));
        }

        private async Task StopCoreAsync()
        {
            var listener = _joystickListener;
            var cts = _cts;
            var loop = _loop;
            _joystickListener = null; _cts = null; _loop = null;

            cts?.Cancel();
            listener?.Dispose();
            if (loop != null)
            {
                try { await loop; } catch { /* cam dung vao */ }
            }
            cts?.Dispose();
        }

        private async Task ReceiveLoopAsync(UdpClient listener, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    var result = await listener.ReceiveAsync(ct);
                    var joystickState = result.Buffer;

                    if (joystickState.Length != 6 || joystickState[0] != 4)
                        continue;

                    var success = _clientsCentral.TryGetClientHandler(result.RemoteEndPoint, out var clientHandler);

                    if (!success)
                        continue;

                    short X = BinaryPrimitives.ReadInt16BigEndian(joystickState.AsSpan(2, 2));
                    short Y = (short)-BinaryPrimitives.ReadInt16BigEndian(joystickState.AsSpan(4, 2));

                    switch (joystickState[1])
                    {
                        case 0:
                            clientHandler?.SetControllerAxis(Xbox360Axis.LeftThumbX, X);
                            clientHandler?.SetControllerAxis(Xbox360Axis.LeftThumbY, Y);
                            break;
                        case 1:
                            clientHandler?.SetControllerAxis(Xbox360Axis.RightThumbX, X);
                            clientHandler?.SetControllerAxis(Xbox360Axis.RightThumbY, Y);
                            break;
                    }
                }
                catch (OperationCanceledException) { break; }
                catch (ObjectDisposedException) { break; }
                catch (SocketException)
                {
                    if (ct.IsCancellationRequested) break;
                    await Task.Delay(250, CancellationToken.None);
                }
            }
        }

        public void Dispose() => _gate.Dispose();
    }
}
