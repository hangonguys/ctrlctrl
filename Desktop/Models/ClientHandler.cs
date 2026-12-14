using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;
using Nefarius.ViGEm.Client.Targets;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System.Net;
using System.Net.Sockets;

namespace Desktop.Models
{
    public partial class ClientHandler : ObservableObject, IEquatable<ClientHandler>, IDisposable
    {
        [ObservableProperty]
        public partial Guid DeviceId { get; private set; }

        [ObservableProperty]
        public partial string DeviceName { get; private set; }

        [ObservableProperty]
        public partial Authentication Auth { get; private set; } = Authentication.Create();

        [ObservableProperty]
        public partial IPEndPoint Endpoint { get; private set; }

        [ObservableProperty]
        public partial bool Activated { get; private set; } = false;

        private readonly Guid _connectionId = Guid.NewGuid();
        private readonly TcpClient _connection;
        private readonly NetworkStream _stream;
        private readonly CancellationTokenSource _cts = new();
        private readonly IXbox360Controller _controller;
        private bool _dirty = false;

        private bool _disposed = false;
        private static readonly byte[] _accept = [1];
        private static readonly byte[] _pong = [5];
        private static readonly byte[] _disconnect = [0];

        private readonly SemaphoreSlim _vibrationGate = new(1, 1);
        private byte[] _vibration = [2, 0];

        public ClientHandler(Guid deviceId, string deviceName, TcpClient connection, IXbox360Controller controller)
        {
            DeviceId = deviceId;
            DeviceName = deviceName;

            Endpoint = (IPEndPoint)connection.Client.RemoteEndPoint!;

            _connection = connection;
            _stream = _connection.GetStream();

            _controller = controller;
            _controller.AutoSubmitReport = false;

            _controller.FeedbackReceived += SendVibration;

            BootstrapConnection(_cts.Token);
        }

        private Task BootstrapConnection(CancellationToken ct)
        {
            return Task.Run(async () =>
            {
                try
                {
                    bool authResult = await AuthenticationFlow(ct);

                    if (!authResult)
                    {
                        await _stream.WriteAsync(_disconnect, ct);
                        Dispose();
                        return;
                    }

                    await _stream.WriteAsync(_accept, ct);
                    _controller.Connect();
                    Activated = true;

                    await ConnectionListener(ct);
                }
                catch { }

                Dispose();
            }, ct);
        }

        private async Task<bool> AuthenticationFlow(CancellationToken ct)
        {
            byte[] flag = new byte[1];
            byte[] code = new byte[4];

            _connection.ReceiveTimeout = 30000;

            int receives = await _stream.ReadAsync(flag, ct);

            if (receives == 0 || flag[0] != 1)
                return false;


            await _stream.ReadExactlyAsync(code, ct);

            return Auth.Verify(code);
        }

        private async Task ConnectionListener(CancellationToken ct)
        {
            byte[] flag = new byte[1];

            byte[] buttonState = new byte[2];
            byte[] joystickState = new byte[5];

            _connection.ReceiveTimeout = 5000;

            while (await _stream.ReadAsync(flag, ct) != 0)
            {
                switch (flag[0])
                {
                    case 2:
                        await _stream.ReadExactlyAsync(buttonState, ct);
                        _controller.SetButtonState(buttonState[0], buttonState[1] == 1);
                        Interlocked.Exchange(ref _dirty, true);
                        break;
                    case 3:
                        await _stream.ReadExactlyAsync(buttonState, ct);
                        _controller.SetSliderValue(buttonState[0], buttonState[1]);
                        Interlocked.Exchange(ref _dirty, true);
                        break;
                    case 4:
                        await _stream.ReadExactlyAsync(joystickState, ct);
                        short X = BitConverter.ToInt16(joystickState[1..3], 0);
                        short Y = BitConverter.ToInt16(joystickState[3..5], 0);

                        switch (joystickState[0])
                        {
                            case 0:
                                _controller.SetAxisValue(Xbox360Axis.LeftThumbX, X);
                                _controller.SetAxisValue(Xbox360Axis.LeftThumbY, Y);
                                break;
                            case 1:
                                _controller.SetAxisValue(Xbox360Axis.RightThumbX, X);
                                _controller.SetAxisValue(Xbox360Axis.RightThumbY, Y);
                                break;
                        }
                        Interlocked.Exchange(ref _dirty, true);
                        break;
                    case 5:
                        await _stream.WriteAsync(_pong, ct);
                        break;
                }
            }
        }

        private void SendVibration(object sender, Xbox360FeedbackReceivedEventArgs ev)
        {
            Task.Run(async () =>
            {
                if (!Activated) return;

                await _vibrationGate.WaitAsync();
                try
                {
                    _vibration[1] = (byte)((ev.LargeMotor * 2 + ev.SmallMotor) / 3);
                    await _stream.WriteAsync(_vibration);
                }
                finally { _vibrationGate.Release(); }
            });
        }

        public void ReportController()
        {
            if (Interlocked.CompareExchange(ref _dirty, false, true) && Activated)
                _controller.SubmitReport();
        }

        public void SetControllerAxis(Xbox360Axis axis, short value)
        {
            if (Activated)
            {
                _controller.SetAxisValue(axis, value);
                Interlocked.Exchange(ref _dirty, true);
            }
        }

        public void DisposeSilenty()
        {
            if (Interlocked.Exchange(ref _disposed, true)) return;
            _ = Cleanup();

            GC.SuppressFinalize(this);
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, true)) return;
            SelfBanish();
            _ = Cleanup();

            GC.SuppressFinalize(this);
        }

        ~ClientHandler()
        {
            if (Interlocked.Exchange(ref _disposed, true)) return;
            SelfBanish();
            _ = Cleanup();
        }

        private async Task Cleanup()
        {
            Activated = false;

            _controller.FeedbackReceived -= SendVibration;
            _controller.Disconnect();
            _cts.Cancel();

            try
            {
                await _connection.GetStream().WriteAsync(_disconnect);
            }
            catch { }

            _connection.Close();
        }

        private void SelfBanish() => WeakReferenceMessenger.Default.Send(new ClientSelfBanishMessage(Endpoint));

        public bool Equals(ClientHandler? other)
        {
            if (other is null) return false;
            return _connectionId == other._connectionId;
        }

        public override bool Equals(object? obj) => Equals(obj as ClientHandler);

        public override int GetHashCode() => _connectionId.GetHashCode();
    }
}
