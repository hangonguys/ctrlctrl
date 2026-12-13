using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace Desktop.Models
{
    [Table("Profiles")]
    public partial class ProfileDefinition(string profileName, double aspectWidth, double aspectHeight) : ObservableObject
    {
        [Key]
        [ObservableProperty]
        public partial Guid ProfileId { get; private set; } = Guid.NewGuid();

        [ObservableProperty]
        public partial string ProfileName { get; set; } = profileName;

        [ObservableProperty]
        public partial List<string> ActiveExecutables { get; set; } = [];

        [ObservableProperty]
        public partial double AspectWidth { get; set; } = aspectWidth;

        [ObservableProperty]
        public partial double AspectHeight { get; set; } = aspectHeight;

        public readonly ObservableCollection<ButtonDefinition> Buttons = [];

        public readonly ObservableCollection<ButtonDefinition> Triggers = [];

        public readonly ObservableCollection<ButtonDefinition> Joysticks = [];

        public string ExportJson() => JsonSerializer.Serialize(this);
    }
}
