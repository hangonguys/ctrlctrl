using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Drawing;

namespace Desktop.Helpers
{
    public class ColorToIntConverter : ValueConverter<Color, int>
    {
        public ColorToIntConverter()
            : base(c => c.ToArgb(), v => Color.FromArgb(v)) { }
    }
}
