using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using Binding = System.Windows.Data.Binding;

namespace WPFLib.Converters
{
    public class EnumToVisibilityConverter:MarkupExtension,IValueConverter
    {
        public object? Parameter { get; set; }
        public override object? ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null) return DependencyProperty.UnsetValue;
            return value.Equals(Parameter) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (!(value is Visibility vis)) return DependencyProperty.UnsetValue;
            return vis.Equals(Visibility.Visible) ? Parameter : Binding.DoNothing;
        }
    }
}
