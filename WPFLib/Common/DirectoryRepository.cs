using System.Collections.ObjectModel;
using System.IO;
using WPFLib.Interfaces;
using WPFLib.ObjectClasses;

namespace WPFLib.Common
{
    public class DirectoryRepository : IDirectoryRepository
    {
        public ObservableCollection<DirectoryItem> LoadLogicalDrivers()
        {
            var res = new ObservableCollection<DirectoryItem>();
            foreach (string s in Directory.GetLogicalDrives())
            {
                var f = new DirectoryItem();
                f.Name = s.TrimEnd('\\');
                f.Tag = s;
                f.IsExpanded = false;
                var d = new DirectoryItem();
                d.Root = f;
                f.Directories = new ObservableCollection<DirectoryItem>();
                f.Directories.Add(d);
                res.Add(f);
            }
            return res;
        }

        public string SetUpInitialPath(DirectoryItem directoryItem,string path)
        {
            var f = directoryItem;
            while (f.Tag != path)
            {
                f.IsExpanded = true;
                f.IsSelected = false;
                f.Directories = LoadSubFolders(f);
                foreach (var fFolder in f.Directories)
                {
                    if (fFolder.Tag != null && !path.Contains(fFolder.Tag))
                        continue;
                    f = fFolder;
                    break;
                }
            }
            f.IsSelected = true;
            var res = f.Tag;
            return res;
        }
        private ObservableCollection<DirectoryItem> LoadSubFolders(DirectoryItem folder)
        {
            var res = new ObservableCollection<DirectoryItem>();
            if (folder.Tag == null) return res;
            foreach (var s in Directory.GetDirectories(folder.Tag))
            {
                var f = new DirectoryItem();
                f.Name = s.Substring(s.LastIndexOf("\\", StringComparison.Ordinal) + 1);
                f.Tag = s;
                f.IsExpanded = false;
                f.Directories = new ObservableCollection<DirectoryItem>();

                try
                {
                    if (HasChild(f.Tag))
                    {
                        var d = new DirectoryItem();
                        d.Root = f;
                        f.Directories.Add(d);
                    }

                    res.Add(f);
                }
                catch (Exception)
                {
                    // you dont have permission
                }
            }

            return res;
        }
        public bool HasChild(string path)
        {
            bool res = false;
            foreach (string unused in Directory.GetDirectories(path))
            {
                res = true;
                break;
            }
            return res;
        }

        public void ExpandDirectory(DirectoryItem b)
        {
            if (b.Root == null)
                return;
            b = b.Root;
            b.Directories = new ObservableCollection<DirectoryItem>();
            if (b.Tag == null) return;
            foreach (var s in Directory.GetDirectories(b.Tag))
            {
                var f = new DirectoryItem();
                f.Name = s.Substring(s.LastIndexOf("\\", StringComparison.Ordinal) + 1);
                f.Tag = s;
                f.IsExpanded = false;
                f.Directories = new ObservableCollection<DirectoryItem>();

                try
                {
                    if (HasChild(f.Tag))
                    {
                        var d = new DirectoryItem();
                        d.Root = f;
                        f.Directories.Add(d);
                    }

                    b.Directories.Add(f);
                }
                catch (Exception)
                {
                    // you dont have permission
                }
            }
        }
    }
}
