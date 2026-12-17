using System.Globalization;
using System.Windows.Data;

namespace Desktop.Helpers.Converters
{
    public class EventArgsWithTransformConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (EventArgs: value as RoutedEventArgs, ViewModel: parameter as Transform);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
