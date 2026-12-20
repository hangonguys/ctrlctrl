using Desktop.Helpers;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;

namespace Desktop.Models
{
    [ComplexType]
    public partial class ButtonDefinition : ObservableObject, IKeyDefinition<Xbox360Button, ButtonProperties>
    {
        [ObservableProperty]
        public partial Xbox360Button KeyCode { get; set; }

        [ObservableProperty]
        public partial Helpers.Transform Transform { get; set; }

        [ObservableProperty]
        public partial ButtonProperties Properties { get; set; }
    }

    [ComplexType]
    public partial class ButtonProperties : ObservableObject
    {
        [ObservableProperty]
        public partial OptionalFeature<int> AutoSpam { get; set; } = new(false, 0);

        [ObservableProperty]
        public partial bool Filled { get; set; } = false;

        [ObservableProperty]
        public partial double CornerRadius { get; set; } = 12;

        [ObservableProperty]
        public partial double BorderThickness { get; set; } = 2;

        [ObservableProperty]
        public partial Color BorderColor { get; set; }

        [ObservableProperty]
        public partial Color FilledColor { get; set; }

        [ObservableProperty]
        public partial bool ToggleFillOnDown { get; set; } = false;
    }
}
