using System.IO;
using System.Text.Json;

namespace Desktop.Resources
{

    public partial class ServerConfig : ObservableObject
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ctrlctrl", "server-config.json"
        );

        [ObservableProperty]
        private string displayName = Environment.MachineName;

        [ObservableProperty]
        private ushort port = 45783;

        public static ServerConfig Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var json = File.ReadAllText(FilePath);
                    return JsonSerializer.Deserialize<ServerConfig>(json) ?? new ServerConfig();
                }
            }
            catch (Exception)
            {
                return new ServerConfig();
            }

            var settings = new ServerConfig();
            try
            {
                settings.Save();
            }
            catch (Exception) { }
            return settings;
        }

        private readonly JsonSerializerOptions Options = new() { WriteIndented = true };

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            var json = JsonSerializer.Serialize(this, Options);

            var tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, json);
            File.Move(tmp, FilePath, overwrite: true);
        }
    }
}
