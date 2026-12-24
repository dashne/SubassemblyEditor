using System.Windows;
using System.Windows.Media;
using Color = System.Windows.Media.Color;
using Point = System.Windows.Point;

namespace WPFLib.Utilities
{
    public static class ColorPickerUtils
    {
        public static LinearGradientBrush? SetupLinearGradientBackground()
        {
            var lg = new LinearGradientBrush
            {
                StartPoint = new Point(0.5, 0),
                EndPoint = new Point(0.5, 1),
                ColorInterpolationMode = ColorInterpolationMode.SRgbLinearInterpolation
            };
            var list = GenerateHsvSpectrum();
            var si = (double)1 / list.Count;
            var i = 0;
            foreach (var color in list)
            {
                lg.GradientStops.Add(new GradientStop(color, i * si));
                i++;
            }
            lg.GradientStops[i - 1].Offset = 1;
            return lg;
        }
        public static Color ConvertHsvToRgb(double h, double s, double v)
        {

            double r, g, b;

            if (Math.Abs(s) < 0.0000001)
            {
                r = v;
                g = v;
                b = v;
            }
            else
            {
                int i;
                double f, p, q, t;


                if (Math.Abs(h - 360) < 0.00000001)
                    h = 0;
                else
                    h /= 60;

                i = (int)Math.Truncate(h);
                f = h - i;

                p = v * (1.0 - s);
                q = v * (1.0 - (s * f));
                t = v * (1.0 - (s * (1.0 - f)));

                switch (i)
                {
                    case 0:
                        r = v;
                        g = t;
                        b = p;
                        break;

                    case 1:
                        r = q;
                        g = v;
                        b = p;
                        break;

                    case 2:
                        r = p;
                        g = v;
                        b = t;
                        break;

                    case 3:
                        r = p;
                        g = q;
                        b = v;
                        break;

                    case 4:
                        r = t;
                        g = p;
                        b = v;
                        break;

                    default:
                        r = v;
                        g = p;
                        b = q;
                        break;
                }

            }



            return Color.FromArgb(255, (byte)(r * 255), (byte)(g * 255), (byte)(b * 255));

        }
        public static List<Color> GenerateHsvSpectrum()
        {

            List<Color> colorsList = new List<Color>(8);


            for (int i = 0; i < 29; i++)
            {

                colorsList.Add(
                    ConvertHsvToRgb(i * 12, 1, 1)

                );

            }
            colorsList.Add(ConvertHsvToRgb(0, 1, 1));


            return colorsList;

        }
    }
}
