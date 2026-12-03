using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;
using EventHook;
using Microsoft.Extensions.Hosting;
using System.Diagnostics;

namespace Desktop.Services
{
    internal class ProcessEventService : IHostedService, IDisposable
    {
        private readonly Lock _messageLock = new();
        private readonly Lock _hookLock = new();
        private EventHookFactory? _eventHookFactory;
        private ApplicationWatcher? _appWatcher;
        private IMessenger _messenger;

        public ProcessEventService(IMessenger messenger)
        {
            _messenger = messenger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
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
            }, cancellationToken);
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            Dispose();
            return Task.CompletedTask;
        }

        private void OnApplicationWindowChanged(object? sender, ApplicationEventArgs e) => PublishProcessDetails(e);

        private void PublishProcessDetails(ApplicationEventArgs e)
        {
            lock (_messageLock)
            {
                if (e.ApplicationData.AppPath.IsWhiteSpace())
                    return;
                _messenger.Send(new ProcessMessage(e.ApplicationData));
                Debug.WriteLine(e.ApplicationData.AppPath);
            }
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
