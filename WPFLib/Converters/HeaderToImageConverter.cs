using System.Globalization;
using System.Windows.Data;

namespace WPFLib.Converters
{
    #region HeaderToImageConverter

    [ValueConversion(typeof(string), typeof(bool))]
    public class HeaderToImageConverter : IValueConverter
    {
        public static HeaderToImageConverter Instance = new HeaderToImageConverter();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            try
            {
                if (value != null && ((string) value).Contains(@"\"))
                {
//                    Uri uri = new Uri("pack://application:,,,/Image/diskdrive.png");
//                    BitmapImage source = new BitmapImage(uri);
//                    return source;
                    return "../Images/diskdrive.png";

                }
                else
                {
//                    Uri uri = new Uri("pack://application:,,,/Image/folder.png");
//                    BitmapImage source = new BitmapImage(uri);
//                    return source;
                    return "../Images/folder.png";
                }
            }
            catch (Exception)
            {
                // ignored
            }

            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException("Cannot convert back");
        }
    }

    #endregion // DoubleToIntegerConverter

}
