using System.ComponentModel.DataAnnotations.Schema;

namespace Desktop.Helpers
{
    [ComplexType]
    public partial class Transform : ObservableObject
    {
        [ObservableProperty]
        public partial double X { get; set; }

        [ObservableProperty]
        public partial double Y { get; set; }

        [ObservableProperty]
        public partial double Width { get; set; }

        [ObservableProperty]
        public partial double Height { get; set; }

        [ObservableProperty]
        public partial double Rotation { get; set; }
    }

    public interface IKeyDefinition<T, P>
    {
        public T KeyCode { get; set; }
        public P Properties { get; set; }
        public Transform Transform { get; set; }
    }

    [ComplexType]
    public partial class OptionalFeature<T>(bool enabled, T value) : ObservableObject
    {
        [ObservableProperty]
        public partial bool Enabled { get; set; } = enabled;
        [ObservableProperty]
        public partial T Value { get; set; } = value;
    }
}
