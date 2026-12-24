using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using WPFLib.Common;

namespace WPFLib.Extensions
{
    public static class GeneralExtensions
    {
        // Helper function to convert column index to Excel column name (e.g., 1 -> A, 2 -> B)
        public static string GetExcelColumnName(this int columnNumber)
        {
            int dividend = columnNumber;
            string columnName = string.Empty;
            while (dividend > 0)
            {
                int modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }
            return columnName;
        }
        // public static KeyValuePair<A, B> GetFirstItem<A, B>(this Dictionary<A, B> dict)
        // {
        //     foreach (var b in dict)
        //     {
        //         return b;
        //     }
        //     throw new InvalidOperationException("Dictionary is empty.");
        // }
        public static bool IsWindowOpen<T>(string name = "") where T : Window
        {
            return string.IsNullOrEmpty(name)
                ? Application.Current.Windows.OfType<T>().Any()
                : Application.Current.Windows.OfType<T>().Any(w => w.Name.Equals(name));

        }
        public static bool GetErrorMessage(ModelWrapper wrapper, string propertyName, out string? errorMessages)
        {
            errorMessages = null;
            if (wrapper.IsValid) return false;
            var et = wrapper.GetErrors(propertyName).Cast<string>().FirstOrDefault();
            return et != null;
        }
        public static string GetErrorMessage(ModelWrapper? wrapper, string? propertyName)
        {
            wrapper.Assert(nameof(wrapper));
            var errorMessages = string.Empty;
            if (wrapper!.IsValid) return errorMessages;
            var et = wrapper.GetErrors(propertyName).Cast<string>().FirstOrDefault();
            return et == null ? errorMessages : et + "\n";
        }
        public static Func<string, string, bool> GetNameComparisonFunction(this NameCondition m, StringComparison comparison = StringComparison.Ordinal)
        {
            Func<string, string, bool> nameComparison;
            switch (m)
            {
                case NameCondition.Prefix:
                    nameComparison = (str, prefix) => PrefixComparison(str, prefix, comparison);
                    break;
                case NameCondition.Full:
                    nameComparison = (str, prefix) => FullComparison(str, prefix, comparison);
                    break;
                case NameCondition.Suffix:
                    nameComparison = (str, prefix) => SuffixComparison(str, prefix, comparison);
                    break;
                case NameCondition.Contains:
                    nameComparison = ContainsComparison;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return nameComparison;
        }

        public static bool IsConditionalEqual(this string? str1, string stringPortion, NameCondition m, StringComparison comparison = StringComparison.Ordinal)
        {
            switch (m)
            {
                case NameCondition.Prefix:
                    return PrefixComparison(str1, stringPortion, comparison);
                case NameCondition.Full:
                    return FullComparison(str1, stringPortion, comparison);
                case NameCondition.Suffix:
                    return SuffixComparison(str1, stringPortion, comparison);
                case NameCondition.Contains:
                    return ContainsComparison(str1, stringPortion);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public static bool PrefixComparison(string? str, string prefix, StringComparison com = StringComparison.Ordinal) =>str != null && str.StartsWith(prefix, com);
        public static bool SuffixComparison(string? str, string suffix, StringComparison com = StringComparison.Ordinal) => str != null && str.EndsWith(suffix, com);
        public static bool FullComparison(string? str, string full, StringComparison com = StringComparison.Ordinal) => str != null && str.Equals(full, com);
        public static bool ContainsComparison(string? str, string contains) => 
            str != null && str.Contains(contains);

        public static bool IsWritable(this DirectoryInfo di)
        {
            try
            {
                var ds = di.GetAccessControl();
                if (ds == null) return false;
                var accessRules = ds.GetAccessRules(true, true, typeof(SecurityIdentifier));
                if (accessRules == null) return false;
                var allowWrite = false;
                foreach (FileSystemAccessRule r in accessRules)
                {
                    if(!r.FileSystemRights.HasFlag(FileSystemRights.Write)) continue;
                    if(r.AccessControlType.HasFlag(AccessControlType.Allow))
                        allowWrite = true;
                    else allowWrite = false;
                }
                return allowWrite;
            }
            catch
            {
                
            }
            return false;
        }
        public static bool IsWritable(this FileInfo fi)
        {
            try
            {
                var ds = fi.GetAccessControl(AccessControlSections.All);
                if (ds == null) return false;
                var accessRules = ds.GetAccessRules(true, true, typeof(SecurityIdentifier));
                if (accessRules == null) return false;
                var allowWrite = false;
                foreach (FileSystemAccessRule r in accessRules)
                {
                    if (!r.FileSystemRights.HasFlag(FileSystemRights.Write)) continue;
                    if (r.AccessControlType.HasFlag(AccessControlType.Allow))
                        allowWrite = true;
                    else allowWrite = false;
                }
                return allowWrite;
            }
            catch
            {
                // ignored
            }

            return false;
        }
        public static string AllErrors(this ModelWrapper? wrapper)
        {
            wrapper.Assert(nameof(wrapper));
            if (wrapper!.IsValid) return string.Empty;
            var str = wrapper.GetValidationErrors();
            var res = new StringBuilder();
            if (!string.IsNullOrEmpty(str)) res.Append(str);
            str = wrapper.GetErrors();
            if (!string.IsNullOrEmpty(str)) res.Append(str);
            return res.ToString();
        }

        public static string GetValidationError(this ValidationError? validationError, string? propertyName)
        {
            var res = string.Empty;
            if (validationError != null)
            {
                string msg;
                if (propertyName != null)
                {
                    var splitted = propertyName.Split('.');
                    msg = " of " + (splitted.Length > 1 ? splitted[1] : propertyName);
                }
                else
                {
                    return res;
                }

                res += validationError.ErrorContent + msg + "\n";
            }

            return res;
        }

        public static string GetValidationErrors(this ModelWrapper? wrapper)
        {
            wrapper.Assert(nameof(wrapper));
            var res = new StringBuilder();
            if (!wrapper!.HasValidationError) return res.ToString();
            foreach (var n in wrapper.GetValidationPropertyNames())
                res.Append(wrapper.GetValidationError(n));

            return res.ToString();
        }

        public static string GetErrors(this ModelWrapper? wrapper)
        {
            wrapper.Assert(nameof(wrapper));
            var res = new StringBuilder();
            if (!wrapper!.HasErrors) return res.ToString();
            foreach (var n in wrapper.GetErrorPropertyNames())
                res.Append(wrapper.GetError(n));

            return res.ToString();
        }

        
        public static BindingList<T> ToBindingList<T>(this IEnumerable list)
        {
            var res = new BindingList<T>();
            foreach (T t in list)
            {
                res.Add(t);
            }
            return res;
        }

        public static void AddList<T>(this BindingList<T> bl, IEnumerable list,bool clearBindingList = false)
        {
            if(clearBindingList) bl.Clear();
            foreach (T t in list)
            {
               bl.Add(t);
            }
        }

        public static string GetDataGridErrors(this IEnumerable<string?>? list)
        {
            var res = new StringBuilder();
            if (list == null) return res.ToString();
            var enumerable = list as string[] ?? list.ToArray();
            if (!enumerable.Any()) return res.ToString();
            foreach (var s in enumerable)
            {
                res.Append(s + "\n");
            }

            return res.ToString();
        }



        // public static int CheckedCount<T>(this ObservableCollectionEx<T> list) where T : ICheckableItem,INotifyPropertyChanged
        // {
        //     return list.Count(i => i.IsChecked);
        // }
        // public static IEnumerable GetCheckedObject<T>(this ObservableCollectionEx<T> list) where T : ICheckableItem, INotifyPropertyChanged
        // {
        //     return list.Where(n => n.IsChecked).Cast<object>();
        // }

        public static string? GetDisplayName(this Enum e)
        {
            return Enum.GetName(e.GetType(), e);
        }

        public static void Assert(this object? obj, string objName)
        {
            if (obj == null) throw new ArgumentNullException(objName);
        }

        
    }
}