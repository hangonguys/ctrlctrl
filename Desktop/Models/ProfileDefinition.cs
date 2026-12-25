using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace Desktop.Models
{
    [Table("Profiles")]
    public partial class ProfileDefinition(string profileName, double width, double height) : ObservableObject
    {
        [Key]
        [ObservableProperty]
        public partial Guid ProfileId { get; private set; } = Guid.NewGuid();

        [ObservableProperty]
        public partial string ProfileName { get; set; } = profileName;

        [ObservableProperty]
        public partial ObservableCollection<string> ActivationPrograms { get; set; } = [];

        [ObservableProperty]
        public partial double Width { get; set; } = width;

        [ObservableProperty]
        public partial double Height { get; set; } = height;

        public ObservableCollection<ButtonDefinition> Buttons { get; set; } = [];

        public ObservableCollection<ButtonDefinition> Triggers { get; set; } = [];

        public ObservableCollection<ButtonDefinition> Joysticks { get; set; } = [];

        public string ExportJson() => JsonSerializer.Serialize(this);
    }
}
