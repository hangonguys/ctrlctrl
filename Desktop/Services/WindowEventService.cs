using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers.Messages;
using EventHook;
using Microsoft.Extensions.Hosting;

namespace Desktop.Services
{
    internal class WindowEventService(IMessenger messenger) : IHostedService, IDisposable
    {
        private readonly Lock _hookLock = new();
        private EventHookFactory? _eventHookFactory;
        private ApplicationWatcher? _appWatcher;

        public async Task StartAsync(CancellationToken ct)
        {
            await Task.Run(() =>
            {
                lock (_hookLock)
                {
                    _eventHookFactory = new();
                    _appWatcher = _eventHookFactory.GetApplicationWatcher();
                    _appWatcher.OnApplicationWindowChange += OnApplicationWindowChanged;
                    _appWatcher.Start().ThrowIfFailed();
                }
            }, ct);
        }

        public Task StopAsync(CancellationToken ct)
        {
            Dispose();
            return Task.CompletedTask;
        }

        private void OnApplicationWindowChanged(object? sender, ApplicationEventArgs e) => PublishProcessDetails(e);

        private void PublishProcessDetails(ApplicationEventArgs e)
        {
            messenger.Send(new WindowMessage(e.ApplicationData));
        }

        public void Dispose()
        {
            lock (_hookLock)
            {
                if (_appWatcher != null)
                {
                    _appWatcher.OnApplicationWindowChange -= OnApplicationWindowChanged;
                    _appWatcher.Dispose();
                }

                _eventHookFactory?.Dispose();

                _eventHookFactory = null;
                _appWatcher = null;
            }
        }
    }
}
