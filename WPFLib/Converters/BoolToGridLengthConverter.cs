using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows;

namespace WPFLib.Converters
{
    public class BoolToGridLengthConverter : MarkupExtension, IValueConverter
    {
        public override object? ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not bool b) return DependencyProperty.UnsetValue;
            var k = b ? GridUnitType.Star : GridUnitType.Auto;
            return new GridLength(1, k);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
