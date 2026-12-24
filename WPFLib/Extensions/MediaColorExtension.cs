namespace WPFLib.Extensions
{
    public static class MediaColorExtension
    {
        public static System.Drawing.Color ToDrawingColor(this System.Windows.Media.Color color)
        {
            return System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B);
        }
        public static int ToOle(this System.Windows.Media.Color color)
        {
            return System.Drawing.ColorTranslator.ToOle(color.ToDrawingColor());
        }
    }
}
