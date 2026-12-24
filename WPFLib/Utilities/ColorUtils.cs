using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Color = System.Windows.Media.Color;

namespace WPFLib.Utilities
{
    public class ColorUtils
    {
        [DllImport("user32.dll")]
        private static extern int GetWindowDC(int hWnd);
        [DllImport("user32.dll")]
        private static extern int ReleaseDC(int hWnd, int hDc);
        [DllImport("gdi32.dll")]
        private static extern int GetPixel(int hdc, int nXPos, int nYPos);

        public static Color GetPixelUnder(int x, int y)
        {
            int lDc = GetWindowDC(0);
            int color = GetPixel(lDc, x, y);
            ReleaseDC(0, lDc);
            byte[] argb = new byte[4];
            //A
            //argb[0] = (byte)((intColor >> 0x18) & 0xffL);
            //B
            argb[1] = (byte)(color & 0xffL);
            //G
            argb[2] = (byte)((color >> 8) & 0xffL);
            //B
            argb[3] = (byte)((color >> 0x10) & 0xffL);

            return Color.FromRgb(argb[1], argb[2], argb[3]);
        }
        public static Color GetAverageColor(Visual visual, int x, int y)
        {
            var size = VisualTreeHelper.GetDescendantBounds(visual).Size;
            Rect re = new Rect(x / size.Width, y / size.Height, 1 / size.Width, 1 / size.Height);
            var bitmap = new RenderTargetBitmap(1, 1, 96, 96, PixelFormats.Pbgra32);
            DrawingVisual dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                dc.DrawRectangle(new VisualBrush() { Visual = visual, Viewbox = re },
                    null, new Rect(0, 0, 1d, 1d));
            }

            bitmap.Render(dv);
            var bytes = new byte[4];
            bitmap.CopyPixels(bytes, 4, 0);
            return Color.FromArgb(bytes[0], bytes[1], bytes[2], bytes[3]);
        }
    }
}
