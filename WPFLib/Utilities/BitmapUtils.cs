using System.Windows.Media.Imaging;

namespace WPFLib.Utilities
{
    public static class BitmapUtils
    {
        public static BitmapImage ToSize(this BitmapImage bmp,int width,int height = -1)
        {
            BitmapImage res = new BitmapImage();
            res.BeginInit();
            res.UriSource = bmp.UriSource;
            res.DecodePixelWidth = width;
            res.DecodePixelHeight = height > 0 ? height:width;
            res.EndInit();
            return res;
        }
    }
}
