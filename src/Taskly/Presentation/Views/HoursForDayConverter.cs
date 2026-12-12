using System.Globalization;
using System.Windows.Data;

namespace Taskly.Presentation.Views;

public class HoursForDayConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2 || values[0] is not Dictionary<DateOnly, double> hoursByDay || values[1] is not DateOnly weekStart)
            return "—";

        if (!int.TryParse(parameter?.ToString(), out var offset))
            return "—";

        var day = weekStart.AddDays(offset);
        return hoursByDay.TryGetValue(day, out var hours) && hours > 0 ? hours.ToString("0.##") : "—";
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
