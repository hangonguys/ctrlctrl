using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Windows.Media;

namespace Desktop.Helpers.Converters
{
    public class ColorToCodeConverter : ValueConverter<Color, string>
    {
        public ColorToCodeConverter()
            : base(c => c.ToString(), v => (Color)ColorConverter.ConvertFromString(v)) { }
    }
}
