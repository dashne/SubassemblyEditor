using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using Orientation = System.Windows.Controls.Orientation;

namespace WPFLib.Converters
{
    public class BoolToOrientation :MarkupExtension, IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not bool v) return null;
            return v as bool? == true ? Orientation.Vertical : Orientation.Horizontal;

        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not Orientation orient) return null;
            return orient == Orientation.Vertical;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }
    }
}
