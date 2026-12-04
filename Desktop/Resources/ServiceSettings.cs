using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;
using Desktop.Models;
using System.IO;
using System.Text.Json;

namespace Desktop.Resources
{

    public partial class ServiceSettings(IMessenger messenger) : ObservableObject
    {
        [ObservableProperty]
        public partial string DisplayName { get; set; } = Environment.MachineName;

        [ObservableProperty]
        public partial ushort Port { get; set; } = 45783;

        [ObservableProperty]
        public partial int PollingRate { get; set; } = 280;

        [ObservableProperty]
        public partial Uri CommunityApi { get; set; } = new("http://127.0.0.1");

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
            catch {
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

        private readonly JsonSerializerOptions Options = new() { WriteIndented = true };

        public void SaveAndNotify()
        {
            Save();
            Notify();
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            var json = JsonSerializer.Serialize(this, Options);

            var tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, json);
            File.Move(tmp, FilePath, overwrite: true);
        }

        public void Notify()
        {
            messenger.Send(new ServiceRestartMessage());
        }
    }
}
