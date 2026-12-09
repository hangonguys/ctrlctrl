using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;
using Desktop.Services;
using QRCoder;
using System.Text;
using System.Threading.Channels;

namespace Desktop.Resources
{
    public partial class QrGeneration : ObservableObject, IRecipient<ServiceRestartMessage>, IRecipient<LocalIpMessage>
    {
        [ObservableProperty]
        public partial byte[] QrImage { get; private set; }

        private readonly ServiceSettings _serviceSettings;
        private readonly LocalIpService _localIpService;

        private readonly Channel<bool> _regenQrRequest = Channel.CreateUnbounded<bool>(new UnboundedChannelOptions { SingleReader = true });

        public QrGeneration(ServiceSettings serviceSettings, LocalIpService localIpService, IMessenger messenger)
        {
            _serviceSettings = serviceSettings;
            _localIpService = localIpService;

            QrImage = PngByteQRCodeHelper.GetQRCode(MakeConnectionString(), QRCodeGenerator.ECCLevel.Q, 20);

            Task.Run(RegenQrLoop);

            messenger.RegisterAll(this);
        }

        public void Receive(LocalIpMessage message)
        {
            _regenQrRequest.Writer.TryWrite(true);
        }

        public void Receive(ServiceRestartMessage message)
        {
            _regenQrRequest.Writer.TryWrite(true);
        }

        private async Task RegenQrLoop()
        {
            await foreach (var _ in _regenQrRequest.Reader.ReadAllAsync())
            {
                QrImage = PngByteQRCodeHelper.GetQRCode(MakeConnectionString(), QRCodeGenerator.ECCLevel.Q, 20);
            }
        }

        private string MakeConnectionString() =>
            $"{ToBase64(_serviceSettings.DisplayName)}|{ToBase64($"{_localIpService.LocalEndpoint}:{_serviceSettings.Port}")}";

        private static string ToBase64(string text) => Convert.ToBase64String(Encoding.UTF8.GetBytes(text ?? ""));
    }
}
