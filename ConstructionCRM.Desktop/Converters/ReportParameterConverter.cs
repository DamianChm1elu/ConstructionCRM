using System;
using System.Globalization;
using System.Windows.Data;

namespace ConstructionCRM.Desktop.Converters
{
    public class ReportParameterConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string text)
            {
                if (text.StartsWith("Uploaded by Customer: "))
                {
                    return text.Replace("Uploaded by Customer: ", "");
                }
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
