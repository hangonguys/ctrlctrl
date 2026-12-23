using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers.Messages;
using System.IO;
using System.Text.Json;
using Wpf.Ui.Appearance;

namespace Desktop.Models
{
    public partial class ServiceSettings : ObservableObject
    {
        [ObservableProperty]
        public partial ApplicationTheme Appearence { get; set; } = ApplicationTheme.Unknown;

        [ObservableProperty]
        public partial string DisplayName { get; set; } = Environment.MachineName;

        [ObservableProperty]
        public partial ushort Port { get; set; } = 45782;

        [ObservableProperty]
        public partial int PollingRate { get; set; } = 280;

        [ObservableProperty]
        public partial Uri CommunityApi { get; set; } = new("http://127.0.0.1");

        private readonly IMessenger? _messenger;

        private static readonly JsonSerializerOptions _serializeOptions = new() { WriteIndented = true };

        public ServiceSettings() { }
        public ServiceSettings(IMessenger messenger) => _messenger = messenger;

        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ctrlctrl", "service-settings.json"
        );

        public static ServiceSettings Load(IMessenger messenger)
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var json = File.ReadAllText(FilePath);
                    return JsonSerializer.Deserialize<ServiceSettings>(json) ?? new ServiceSettings(messenger);
                }
            }
            catch
            {
                try { File.Move(FilePath, FilePath + ".bad", overwrite: true); } catch { }
            }

            var settings = new ServiceSettings(messenger);
            try
            {
                settings.Save();
            }
            catch (Exception) { }
            return settings;
        }

        public void SaveAndNotify()
        {
            Save();
            if (_messenger != null)
                Load(_messenger);
            Notify();
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            var json = JsonSerializer.Serialize(this, _serializeOptions);

            var tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, json);
            File.Move(tmp, FilePath, overwrite: true);
        }

        public void Notify() => _messenger?.Send(new ServiceRestartMessage());
    }
}
