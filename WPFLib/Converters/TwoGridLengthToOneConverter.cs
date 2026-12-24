using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace WPFLib.Converters
{
    public class TwoGridLengthToOneConverter : MarkupExtension,IMultiValueConverter
    {
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }

        public object Convert(object?[]? values, Type targetType, object? parameter, CultureInfo culture)
        {
            var d = 0.0;
            if (values == null) return DependencyProperty.UnsetValue;
            foreach (var v in values)
            {
                if (v is GridLength gd) d += gd.Value;
            }
            return new GridLength(d);
        }

        public object[] ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
