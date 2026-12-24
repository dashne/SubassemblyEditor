using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace WPFLib.Converters
{
    public class InverseBooleanToVisibilityConverter :MarkupExtension, IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if(targetType != typeof(Visibility))
                throw new InvalidOperationException("Invalid use of inverseBooleanConverter");
            if (value != null && !(bool) value)
                return Visibility.Visible;
            else
            {
                return Visibility.Collapsed;
            }
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (!(value is Visibility vis)) return DependencyProperty.UnsetValue;
            return vis != Visibility.Visible;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }
    }
}
