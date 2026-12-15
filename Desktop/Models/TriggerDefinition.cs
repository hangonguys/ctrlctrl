using Desktop.Helpers;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System.Drawing;

namespace Desktop.Models
{
    public partial class TriggerDefinition(
        Xbox360Slider keyCode,
        KeyTransform keyTransform,
        TriggerProperties properties
    ) : ObservableObject, IKeyDefinition<Xbox360Slider, TriggerProperties>
    {
        [ObservableProperty]
        public partial Xbox360Slider KeyCode { get; set; } = keyCode;

        [ObservableProperty]
        public partial KeyTransform Transform { get; set; } = keyTransform;

        [ObservableProperty]
        public partial TriggerProperties Properties { get; set; } = properties;
    }

    public partial class TriggerProperties : ObservableObject
    {
        [ObservableProperty]
        public partial OptionalFeature<int> AutoSpam { get; set; } = new(false, 0);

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
