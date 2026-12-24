using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using WPFLib.Common;
using WPFLib.Interfaces;

namespace WPFLib.ObjectClasses
{
    public class FolderItem : Bindable, ICheckableItem
    {
        private string? _name;

        public string? Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        private bool _isChecked;

        public bool IsChecked
        {
            get => _isChecked;
            set => SetProperty(ref _isChecked, value);
        }
    }

    public class DirectoryItem : INotifyPropertyChanged
    {
        private ObservableCollection<DirectoryItem> _directories = new ObservableCollection<DirectoryItem>();

        private ExtensionClass? _fileExtensionSearch;


        private bool _isExpanded;

        private bool _isSelected;
        private string? _name;


        private DirectoryItem? _root;


        private string? _tag;

        public DirectoryItem()
        {
            Directories = new ObservableCollection<DirectoryItem>();
        }

        public string? Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public DirectoryType DirectoryType { get; set; }

        public string? Tag
        {
            get => _tag;
            set
            {
                if (_tag != value)
                {
                    _tag = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded != value)
                {
                    _isExpanded = value;
                    OnPropertyChanged();
                }

                if (_isExpanded)
                    LoadDirectories(FileExtensionSearch);
            }
        }

        public string Icon
        {
            get
            {
                switch (DirectoryType)
                {
                    case DirectoryType.Drive:
                        return "../Images/diskdrive.png";
                    case DirectoryType.File:
                        return "../Images/file.png";
                    case DirectoryType.Folder:
                        return "../Images/folder.png";
                    default:
                        return "../Images/folder.png";
                }
            }
        }

        public ExtensionClass? FileExtensionSearch
        {
            get => _fileExtensionSearch;
            set
            {
                _fileExtensionSearch = value;
                OnPropertyChanged();
            }
        }

        public DirectoryItem? Root
        {
            get => _root;
            set
            {
                if (_root == value)
                    return;
                _root = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<DirectoryItem> Directories
        {
            get => _directories;
            set
            {
                if (_directories != value)
                {
                    _directories = value;
                    OnPropertyChanged();
                }
            }
        }

        //------------------------------------------------------------------------------

        public event PropertyChangedEventHandler? PropertyChanged;

        private void LoadDirectories(ExtensionClass? ext)
        {
            Directories = new ObservableCollection<DirectoryItem>();
            
            foreach (var s in Directory.GetDirectories(Tag!))
            {
                var f = new DirectoryItem
                {
                    Root = this,
                    IsExpanded = false,
                    Directories = new ObservableCollection<DirectoryItem>(),
                    Tag = s,
                    IsSelected = false,
                    FileExtensionSearch = ext,
                    DirectoryType = DirectoryType.Folder,
                    Name = Path.GetFileName(s)
                };
                try
                {
                    var flag = HasChild(f.Tag);
                    if (flag == null)
                        continue;
                    if (flag == true)
                        f.Directories.Add(new DirectoryItem());
                    Directories.Add(f);
                }
                catch (UnauthorizedAccessException ua)
                {
                    Trace.WriteLine(ua.Message);
                }
                catch (Exception ex)
                {
                    Trace.WriteLine(ex.Message);
                }
            }

            if (ext != null) LoadFiles(ext);
        }

        private void LoadFiles(ExtensionClass ext)
        {
            //if (Directories == null) Directories = new ObservableCollection<DirectoryItem>();
            foreach (var s in Directory.GetFiles(Tag!))
            {
                var f = new DirectoryItem
                {
                    Root = this,
                    IsExpanded = false,
                    Directories = new ObservableCollection<DirectoryItem>(),
                    Tag = s,
                    IsSelected = false,
                    DirectoryType = DirectoryType.File,
                    Name = Path.GetFileName(s)
                };
                if (ext.Index == 0)
                {
                    Directories.Add(f);
                }
                else
                {
                    if (ext.Extension != null && f.Name.EndsWith(ext.Extension))
                        Directories.Add(f);
                }
            }
        }

        public bool? HasChild(string path)
        {
            try
            {
                //var res = File.GetAttributes(path) & FileAttributes.Hidden;
                if ((File.GetAttributes(path) & FileAttributes.Hidden) == FileAttributes.Hidden)
                    return null;
                return Directory.GetDirectories(path).Length > 0;
            }
            catch (UnauthorizedAccessException ua)
            {
                Trace.WriteLine(ua.Message);
            }
            catch (IOException ex)
            {
                Trace.WriteLine(ex.Message);
            }

            return false;
        }

        public static ObservableCollection<DirectoryItem> LoadLogicalDrivers(ExtensionClass? ext = null)
        {
            var res = new ObservableCollection<DirectoryItem>();
            foreach (var s in Directory.GetLogicalDrives())
            {
                var f = new DirectoryItem();
                f.Name = s.TrimEnd('\\');
                f.Tag = s;
                f.FileExtensionSearch = ext;
                f.IsExpanded = false;
                f.IsSelected = false;
                f.DirectoryType = DirectoryType.Drive;
                var d = new DirectoryItem();
                d.Root = f;
                f.Directories = new ObservableCollection<DirectoryItem>();
                f.Directories.Add(d);
                res.Add(f);
            }

            return res;
        }

        public static DirectoryItem? SetupInitialPath(ObservableCollection<DirectoryItem> directories, ExtensionClass extc, string path)
        {
            var contained = directories.Where(r => path.Contains(r.Tag!))
                .Select(r => r).ToList();
            DirectoryItem? f = null;
            var splitted = path.Split(Path.DirectorySeparatorChar);
            var str = splitted[0];
            var i = 0;
            if (contained.Count > 0)
            {
                f = contained[0];
                while (f.Tag != path)
                {
                    f.IsExpanded = true;
                    var ds = f.Directories;
                    i++;
                    str = str + Path.DirectorySeparatorChar + splitted[i];
                    foreach (var item in ds)
                    {
                        if (!str.Equals(item.Tag) || item.DirectoryType == DirectoryType.File)
                            continue;
                        f = item;
                        break;
                    }
                }

                f.IsSelected = true;
            }

            return f;
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}