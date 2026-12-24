using System.Windows.Media;
using WPFLib.CustomControls;
using WPFLib.Interfaces;

namespace WPFLib.Common
{
    public class ShowColorBox : IShowColorBox
    {
        public bool ShowColorPicker(ref SolidColorBrush? scb)
        {
            var dlg = new ColorPicker();
            var res = dlg.ShowDialog();
            if (res is null or false) return false;
            scb = dlg.SelectedColor;
            return true;
        }
    }
}
