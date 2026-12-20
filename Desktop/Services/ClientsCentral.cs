using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers.Messages;
using Desktop.Models;
using Microsoft.Extensions.Hosting;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Runtime.InteropServices;

namespace Desktop.Services
{
    public partial class ClientsCentral : ObservableObject, IHostedService, IRecipient<ClientSelfBanishMessage>, IRecipient<ServiceRestartMessage>, IDisposable
    {
        private readonly ConcurrentDictionary<IPEndPoint, ClientHandler> _clients = new();

        private readonly ObservableCollection<KeyValuePair<IPEndPoint, ClientHandler>> _observableClients = [];

        /// <summary>
        /// This field is only used to display on the UI.
        /// </summary>
        public ReadOnlyObservableCollection<KeyValuePair<IPEndPoint, ClientHandler>> ObservableClients { get; }

        private readonly SemaphoreSlim _gate = new(1, 1);
        private CancellationTokenSource? _cts;
        private Thread? _loop;
        private bool _stopped;
        private readonly ServiceSettings _serviceSettings;

        public ClientsCentral(ServiceSettings serviceSettings, IMessenger messenger)
        {
            ObservableClients = new(_observableClients);
            _serviceSettings = serviceSettings;
            messenger.RegisterAll(this);
        }

        public void Receive(ServiceRestartMessage message) => Task.Run(RestartAsync);

        public async Task StartAsync(CancellationToken ct) => await RestartAsync();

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
            catch { }
            finally { _gate.Release(); }
        }

        private void StartCore()
        {
            var cts = new CancellationTokenSource();
            _cts = cts;
            _loop = new(async () => await PollControllers(cts.Token))
            {
                Priority = ThreadPriority.Highest,
                IsBackground = true,
            };
            _loop.Start();
        }

        private async Task StopCoreAsync()
        {
            _cts?.Cancel();

            foreach (var client in _clients.Values)
            {
                client.DisposeSilenty();
            }

            _clients.Clear();
            Application.Current.Dispatcher.Invoke(_observableClients.Clear);

            _cts?.Dispose();
            _cts = null;
        }

        [LibraryImport("winmm.dll", EntryPoint = "timeBeginPeriod")]
        private static partial uint TimeBeginPeriod(uint ms);

        [LibraryImport("winmm.dll", EntryPoint = "timeEndPeriod")]
        private static partial uint TimeEndPeriod(uint ms);

        public async Task PollControllers(CancellationToken ct)
        {
            int rate = 1000 / _serviceSettings.PollingRate;
            _ = TimeBeginPeriod((uint)rate);

            try
            {
                while (!ct.IsCancellationRequested)
                {
                    foreach (var client in _clients)
                        client.Value.ReportController();
                    Thread.Sleep(rate);
                }
            }
            finally
            {
                _ = TimeEndPeriod((uint)rate);
            }
        }

        public bool TryGetClientHandler(IPEndPoint endpoint, [MaybeNullWhen(false)] out ClientHandler clientHandler) =>
            _clients.TryGetValue(endpoint, out clientHandler);

        public void AddClient(ClientHandler client)
        {
            var result = _clients.TryAdd(client.Endpoint, client);

            if (result)
                Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    int index = FindIndex(client.Endpoint);
                    var item = new KeyValuePair<IPEndPoint, ClientHandler>(client.Endpoint, client);
                    if (index >= 0) _observableClients[index] = item;
                    else _observableClients.Add(item);
                });
        }

        public void Receive(ClientSelfBanishMessage message) => RemoveClient(message.Value);

        public void RemoveClient(ClientHandler client) => RemoveClient(client.Endpoint);

        public void RemoveClient(IPEndPoint endpoint)
        {
            var result = _clients.TryRemove(endpoint, out ClientHandler? client);

            if (!result || client == null) return;

            client.Dispose();

            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                int index = FindIndex(endpoint);
                if (index >= 0) _observableClients.RemoveAt(index);
            });
        }

        private int FindIndex(IPEndPoint endpoint)
        {
            for (int index = 0; index < ObservableClients.Count; index++)
                if (ObservableClients[index].Key.Equals(endpoint)) return index;
            return -1;
        }

        public void Dispose()
        {
            _gate.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
