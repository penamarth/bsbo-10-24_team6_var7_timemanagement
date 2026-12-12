using System.Globalization;
using System.Windows.Data;

namespace Taskly.Presentation.Views;

public class DateOnlyConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            DateOnly date => date.ToDateTime(TimeOnly.MinValue),
            DateTime dateTime => DateOnly.FromDateTime(dateTime),
            _ => null
        };
    }

    public object? ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            DateTime dateTime => DateOnly.FromDateTime(dateTime),
            DateOnly date => date.ToDateTime(TimeOnly.MinValue),
            _ => null
        };
    }
}
