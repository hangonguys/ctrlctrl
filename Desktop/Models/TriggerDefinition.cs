using Desktop.Helpers;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;

namespace Desktop.Models
{
    [ComplexType]
    public partial class TriggerDefinition : ObservableObject, IKeyDefinition<Xbox360Slider, TriggerProperties>
    {
        [ObservableProperty]
        public partial Xbox360Slider KeyCode { get; set; }

        [ObservableProperty]
        public partial Helpers.Transform Transform { get; set; }

        [ObservableProperty]
        public partial TriggerProperties Properties { get; set; }
    }

    [ComplexType]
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
        public partial Brush BorderColor { get; set; }

        [ObservableProperty]
        public partial Brush FilledColor { get; set; }

        [ObservableProperty]
        public partial bool ToggleFillOnDown { get; set; } = false;
    }
}
