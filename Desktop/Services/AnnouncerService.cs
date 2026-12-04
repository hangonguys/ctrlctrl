using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;
using Desktop.Resources;
using Microsoft.Extensions.Hosting;
using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text;

internal sealed class AnnouncerService(ServiceSettings serverConfig) : IHostedService, IRecipient<LocalIpMessage>, IRecipient<ServerRestartMessage>, IDisposable
{
    private static readonly IPEndPoint Group = new(IPAddress.Parse("224.3.29.115"), 45783);

    private readonly SemaphoreSlim _gate = new(1, 1);
    private UdpClient? _announcer;
    private CancellationTokenSource? _cts;
    private Task? _loop;
    private bool _stopped;

    public void Receive(LocalIpMessage message)
    {
        _ = RestartAsync();
    }

    public void Receive(ServerRestartMessage message)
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
        UdpClient announcer = new();

        try
        {
            announcer.ExclusiveAddressUse = false;
            announcer.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            announcer.Client.Bind(new IPEndPoint(IPAddress.Any, Group.Port));

            announcer.JoinMulticastGroup(Group.Address, IPAddress.Any);
        }
        catch
        {
            announcer.Dispose();
            throw;
        }

        var cts = new CancellationTokenSource();
        _announcer = announcer;
        _cts = cts;
        _loop = Task.Run(() => ReceiveLoopAsync(announcer, cts.Token));
    }

    private async Task StopCoreAsync()
    {
        var client = _announcer;
        var cts = _cts;
        var loop = _loop;
        _announcer = null; _cts = null; _loop = null;

        cts?.Cancel();
        client?.Dispose();
        if (loop != null)
        {
            try { await loop; } catch { /* cam dung vao */ }
        }
        cts?.Dispose();
    }

    private byte[] MakeReply()
    {
        const int headerLength = 3;
        int nameLength = Encoding.UTF8.GetByteCount(serverConfig.DisplayName);

        var reply = new byte[headerLength + nameLength];
        reply[0] = 1;
        BinaryPrimitives.WriteUInt16BigEndian(reply.AsSpan(1), serverConfig.Port);
        Encoding.UTF8.GetBytes(serverConfig.DisplayName, reply.AsSpan(headerLength));

        return reply;
    }

    private async Task ReceiveLoopAsync(UdpClient client, CancellationToken ct)
    {
        byte[] reply = MakeReply();

        while (!ct.IsCancellationRequested)
        {
            try
            {
                var result = await client.ReceiveAsync(ct);
                var data = result.Buffer;

                if (data.Length != 0 && data[0] == 0)
                {
                    client.Send(reply, result.RemoteEndPoint);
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