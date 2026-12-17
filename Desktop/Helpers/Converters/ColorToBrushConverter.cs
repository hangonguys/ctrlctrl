using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Desktop.Helpers.Converters
{
    class ColorToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not Color color)
                throw new ArgumentException("Value is not System.Windows.Media.Color");

            var brush = new SolidColorBrush(color);
            if (brush.CanFreeze)
                brush.Freeze();

            return brush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not SolidColorBrush brush)
                throw new ArgumentException("Value is not System.Windows.Media.Brush");

            return brush.Color;
        }
    }
}
