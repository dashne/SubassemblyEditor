using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows;
using System.Windows.Markup;

namespace WPFLib.Converters
{
    public class NullToVisibilityConverter : MarkupExtension, IValueConverter
    {
        /// <summary>
        /// Converts a null value to Visibility.Collapsed and a non-null value to Visibility.Visible.
        /// </summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // If the value is null, return Collapsed; otherwise, return Visible
            return value == null ? Visibility.Collapsed : Visibility.Visible;
        }

        /// <summary>
        /// Converts back from Visibility to the original value (not typically used in this scenario).
        /// </summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        public override object? ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }
    }
}
