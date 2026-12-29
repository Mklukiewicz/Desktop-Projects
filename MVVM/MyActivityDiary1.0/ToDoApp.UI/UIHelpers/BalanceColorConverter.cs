using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ToDoApp.UI.UIHelpers
{
    public class BalanceColorConverter : IValueConverter
    {
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            if (value is float balance)
            {
                if (balance > 0)
                    return Brushes.ForestGreen;

                if (balance < 0)
                    return Brushes.Red;
            }

            return Brushes.Gray;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}