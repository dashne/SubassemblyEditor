using System.Windows.Media;

namespace WPFLib.Interfaces
{
    public interface IShowColorBox
    {
        bool ShowColorPicker(ref SolidColorBrush? scb);
    }
}
