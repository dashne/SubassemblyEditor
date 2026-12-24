using System.ComponentModel;
using WPFLib.Common;

namespace WPFLib.ObjectClasses
{
    public class ExtensionClass : ModelWrapper
    {
        private string? _extension;
        private string? _fileTypeName;
        private int _index;

        public int Index
        {
            get => _index;
            set => SetValue(ref _index , value);
        }

        public string? FileTypeName
        {
            get => _fileTypeName;
            set => SetValue(ref _fileTypeName , value);
        }

        public string? Extension
        {
            get => _extension;
            set => SetValue(ref _extension , value);
        }

        public string DisplayForm => $"{FileTypeName} {Extension}";

        /////
        /// 
        /// Extension Format is as : Text File,(.txt) | Comma Separated Variable,(.csv)
        /// 

        public static BindingList<ExtensionClass> GetExtensionList(string? extHolder = null)
        {
            var res = new BindingList<ExtensionClass>();
            var defaultExt = new ExtensionClass
            {
                Index = 0,
                FileTypeName = "All File",
                Extension = ""
            };
            res.Add(defaultExt);
            if (extHolder != null)
            {
                var exts = extHolder.Split('|');
                var count = 1;
                foreach (var ext in exts)
                {
                    var parts = ext.Split(',');
                    if (parts.Length < 1)
                        continue;
                    if (!parts[1].Contains("(") || !parts[1].Contains(")"))
                        continue;
                    if (parts[0].EndsWith(" "))
                        parts[0] = parts[0].TrimEnd(' ');
                    if (parts[0].StartsWith(" "))
                        parts[0] = parts[0].TrimStart(' ');
                    var si = parts[1].IndexOf("(", StringComparison.Ordinal);
                    var ex = parts[1].Remove(0, si + 1);
                    si = ex.IndexOf(")", StringComparison.Ordinal);
                    ex = ex.Remove(si);
                    if (ex.EndsWith(" "))
                        ex = ex.TrimEnd(' ');
                    if (ex.StartsWith(" "))
                        ex = ex.TrimStart(' ');
                    var d = new ExtensionClass
                    {
                        Index = count,
                        FileTypeName = parts[0],
                        Extension = ex
                    };
                    res.Add(d);
                    count++;
                }
            }
            return res;
        }


        // public static ObservableCollectionEx<ExtensionClass> GetExtensionList(string extHolder = null)
        // {
        //     var res = new ObservableCollectionEx<ExtensionClass>();
        //     var defaultExt = new ExtensionClass
        //     {
        //         Index = 0,
        //         FileTypeName = "All File",
        //         Extension = ""
        //     };
        //     res.Add(defaultExt);
        //     if (extHolder != null)
        //     {
        //         var exts = extHolder.Split('|');
        //         var count = 1;
        //         foreach (var ext in exts)
        //         {
        //             var parts = ext.Split(',');
        //             if (parts.Length < 1)
        //                 continue;
        //             if (!parts[1].Contains("(") || !parts[1].Contains(")"))
        //                 continue;
        //             if (parts[0].EndsWith(" "))
        //                 parts[0] = parts[0].TrimEnd(' ');
        //             if (parts[0].StartsWith(" "))
        //                 parts[0] = parts[0].TrimStart(' ');
        //             var si = parts[1].IndexOf("(");
        //             var ex = parts[1].Remove(0, si + 1);
        //             si = ex.IndexOf(")");
        //             ex = ex.Remove(si);
        //             if (ex.EndsWith(" "))
        //                 ex = ex.TrimEnd(' ');
        //             if (ex.StartsWith(" "))
        //                 ex = ex.TrimStart(' ');
        //             var d = new ExtensionClass
        //             {
        //                 Index = count,
        //                 FileTypeName = parts[0],
        //                 Extension = ex
        //             };
        //             res.Add(d);
        //             count++;
        //         }
        //     }
        //     return res;
        // }
    }
}
