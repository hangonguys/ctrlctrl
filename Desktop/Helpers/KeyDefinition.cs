namespace Desktop.Helpers
{
    public class KeyTransform
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public double Rotation { get; set; }
    }

    public interface IKeyDefinition<T, P>
    {
        public T KeyCode { get; set; }
        public P Properties { get; set; }
        public KeyTransform Transform { get; set; }
    }

    public class OptionalFeature<T>(bool enabled, T value)
    {
        public bool Enabled { get; set; } = enabled;
        public T Value { get; set; } = value;
    }
}
