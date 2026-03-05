using System.Globalization;
using System.Windows.Data;

namespace HanaPOS.Converters;

public class BoolToOnOffConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is bool b && b ? "ON" : "NO";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is string s && string.Equals(s, "ON", StringComparison.OrdinalIgnoreCase);
}
