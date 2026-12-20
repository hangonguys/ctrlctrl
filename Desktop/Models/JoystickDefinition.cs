using Desktop.Helpers;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;

namespace Desktop.Models
{
    [ComplexType]
    public partial class JoystickDefinition : ObservableObject, IKeyDefinition<Xbox360Axis, JoystickProperties>
    {
        [ObservableProperty]
        public partial Xbox360Axis KeyCode { get; set; }

        [ObservableProperty]
        public partial Helpers.Transform Transform { get; set; }

        [ObservableProperty]
        public partial JoystickProperties Properties { get; set; }
    }

    [ComplexType]
    public partial class JoystickProperties : ObservableObject
    {
        [ObservableProperty]
        public partial OptionalFeature<double> AccelerationBased { get; set; } = new(false, 0);

        [ObservableProperty]
        public partial bool Filled { get; set; } = false;

        [ObservableProperty]
        public partial double BorderRadius { get; set; } = 12;

        [ObservableProperty]
        public partial double BorderStroke { get; set; } = 2;

        [ObservableProperty]
        public partial Brush BorderColor { get; set; }

        [ObservableProperty]
        public partial Brush FilledColor { get; set; }

        [ObservableProperty]
        public partial bool ToggleFillOnDown { get; set; } = false;
    }
}
