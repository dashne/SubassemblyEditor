using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace WPFLib.Extensions
{
    public static class ImageExtension
    {
        [DllImport("gdi32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DeleteObject(IntPtr obj);
        //public static BitmapSource? ToBitmapSource(this Bitmap source)
        //{
        //    BitmapSource? res;
        //    var hb = source.GetHbitmap();
        //    try
        //    {
        //        res = Imaging.CreateBitmapSourceFromHBitmap(hb, IntPtr.Zero, Int32Rect.Empty,
        //            BitmapSizeOptions.FromEmptyOptions());
        //    }
        //    catch (Win32Exception)
        //    {
        //        res = null;
        //    }
        //    finally
        //    {
        //        DeleteObject(hb);
        //    }
        //    return res;
        //}

        public static BitmapSource? BitmapSourceFromHBitmap( IntPtr hb, bool deleteHbPtr)
        {
            if (hb == IntPtr.Zero) throw new ArgumentNullException(nameof(hb));
            BitmapSource? res;
            try
            {
                res = Imaging.CreateBitmapSourceFromHBitmap(hb, IntPtr.Zero, Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
            }
            catch (Win32Exception)
            {
                res = null;
            }
            finally
            {
                if (deleteHbPtr)
                    DeleteObject(hb);
            }
            return res;
        }
    }
}
