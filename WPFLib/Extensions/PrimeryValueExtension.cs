using System.IO;
using System.Text.RegularExpressions;
using WPFLib.Common;

namespace WPFLib.Extensions
{
    public static class PrimaryValueExtension
    {
        public static bool IsDirectory(this string path)
        {
            return Directory.Exists(path);
        }
        public static bool IsFile(this string path)
        {
            return File.Exists(path);
        }
        public static double GetFraction(this double val)
        {
            return val - (int) val;
        }

        public static double GetToStationHead(this double val, double stationInterval)
        {
            if(stationInterval <= 0) throw  new InvalidDataException("StationInterval must be greater than 0");
            var div = val / stationInterval;
            var rem = 1 - div.GetFraction();
            return rem * stationInterval;
        }
        public static string ToStationFormat(this double val, int precision = 3)
        {
            var str = "";
            for (var i = 0; i < precision; i++)
            {
                str += "0";
            }

            str = "{0:0+000." + str + "}";
            return string.Format(str, val.Precision(precision));
        }
        public static string ToStationFormat(this double station, int stationingNumber,int precision)
        {
            var str = ".";
            for (var i = 0; i < precision; i++)
            {
                str += "0";
            }

            var str2 = string.Empty;
            for (int i = 0; i < stationingNumber; i++)
            {
                str2 += "0";
            }
            var str3 = "{0:0+"+str2 + str + "}";
            return string.Format(str3, station.Precision(precision));
        }
        public static double Precision(this double val, int precision = 3)
        {
            if (precision < 0) precision = 0;
            return Math.Round(val, precision);
        }
        public static double ToPercent(this double val)
        {
            return val * 100.0;
        }
        public static double FromPercent(this double val)
        {
            return val / 100.0;
        }
        public static double Half(this double val)
        {
            return val / 2.0;
        }

        public static double ToDegree(this double value)
        {
            return 180.0 * value / Math.PI;
        }
        public static double ToRadian(this double value)
        {
            return value * Math.PI / 180.0;
        }

        public static bool FixEqual(this double v1, double v2, double epsilon = 0.00000001)
        {
            return Math.Abs(v1 - v2) <= epsilon;
        }
        public static bool ToDouble(this string str,out double res)
        {
            return double.TryParse(str, out res);
        }
        public static bool ToDouble(this string str, string[] removingTexts, out double res, bool ignoreCase = false)
        {
            var ig = ignoreCase ? RegexOptions.IgnoreCase : RegexOptions.None;
            foreach (var rt in removingTexts)
            {
                str = Regex.Replace(str, rt, "", ig);
            }
            str = Regex.Replace(str, @"\s+", "");
            return double.TryParse(str, out res);
        }

        public static bool ToInt(this string str, out int res)
        {
            return (int.TryParse(str, out res));
        }

        public static bool IsValueWithin(this double station, double v1, double v2)
        {
            var a = Math.Min(v1, v2);
            var b = Math.Max(v1, v2);
            if (station >= a && station <= b) return true;
            return false;
        }

        public static string[] SplitByUpperCase(string str)
        {
            return Regex.Split(str, @"(?<!^)(?=[A-Z])");
        }

        public static bool Interpolate(this double h, double h1, double v1, double h2, double v2,out double result)
        {
            result = double.NaN;
            var dh = h2 - h1;
            var dv = v2 - v1;
            if (dh.FixEqual(0)) return true;
            
            result = (v1 + (h - h1) * dv /dh);
            return true;
        }

        public static bool EqualCondition(this double currentValue, DecimalCondition condition, double value)
        {
            switch (condition)
            {
                case DecimalCondition.Equal:
                    return currentValue.DoubleEqual(value);
                case DecimalCondition.EqualOrGreater:
                    return currentValue.DoubleEqualOrGreater(value);
                case DecimalCondition.EqualOrSmaller:
                    return currentValue.DoubleEqualOrSmaller(value);
                case DecimalCondition.Greater:
                    return currentValue.DoubleGreater(value);
                case DecimalCondition.Smaller:
                    return currentValue.DoubleSmaller(value);
            }

            return false;
        }

        //I want these extension to be used here only
        private static bool DoubleEqual(this double currentValue, double value,double epsilon = 0.00000001)=> Math.Abs(currentValue - value) < epsilon;
        private static bool DoubleEqualOrGreater(this double currentValue, double value,double epsilon = 0.00000001) => Math.Abs(currentValue - value) >= epsilon;
        private static bool DoubleEqualOrSmaller(this double currentValue, double value,double epsilon = 0.00000001) => Math.Abs(currentValue - value) <= epsilon;
        private static bool DoubleSmaller(this double currentValue, double value,double epsilon = 0.00000001) => Math.Abs(currentValue - value) < epsilon;
        private static bool DoubleGreater(this double currentValue, double value,double epsilon = 0.00000001) => Math.Abs(currentValue - value) > epsilon;
    }
}
