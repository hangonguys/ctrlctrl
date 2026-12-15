using Desktop.Helpers;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System.Drawing;

namespace Desktop.Models
{
    public partial class JoystickDefinition(
        Xbox360Axis keyCode,
        KeyTransform keyTransform,
        JoystickProperties properties
    ) : ObservableObject, IKeyDefinition<Xbox360Axis, JoystickProperties>
    {
        [ObservableProperty]
        public partial Xbox360Axis KeyCode { get; set; } = keyCode;

        [ObservableProperty]
        public partial KeyTransform Transform { get; set; } = keyTransform;

        [ObservableProperty]
        public partial JoystickProperties Properties { get; set; } = properties;
    }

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
        public partial Color BorderColor { get; set; }

        [ObservableProperty]
        public partial Color FilledColor { get; set; }

        [ObservableProperty]
        public partial bool ToggleFillOnDown { get; set; } = false;
    }
}
