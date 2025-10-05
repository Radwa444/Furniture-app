using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Furniture_app.Utilities.NewFolder
{
    public class TruncateConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if(value is string text && !string.IsNullOrEmpty(text))
            {
                int spaceIndex = text.IndexOf(' ');
                if (spaceIndex > 0) return text.Substring(0, spaceIndex) + "...";

                return text;
            }
            return string.Empty;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
