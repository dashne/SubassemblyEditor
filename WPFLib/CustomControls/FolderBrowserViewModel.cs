using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using WPFLib.Common;
using WPFLib.ObjectClasses;
using WPFLib.Wrappers;

namespace WPFLib.CustomControls
{
    public enum BrowserMode
    {
        FolderBrowser,
        SavingFileDialog,
        OpenFileDialog
    }

    public class FolderBrowserViewModel : Bindable
    {
        private BrowserMode _dialogMode;

        public BrowserMode DialogMode
        {
            get => _dialogMode;
            set
            {
                SetProperty(ref _dialogMode, value);
                switch (DialogMode)
                {
                    case BrowserMode.SavingFileDialog:
                        EnableFileName = true;
                        EnableFileType = true;
                        break;
                    case BrowserMode.OpenFileDialog:
                        EnableFileName = false;
                        EnableFileType = true;
                        break;
                    default:
                        EnableFileName = false;
                        EnableFileType = false;
                        break;
                }
            }
        }

        private BindingList<ExtensionClass> _extensions;

        public BindingList<ExtensionClass> Extensions
        {
            get => _extensions;
            set => SetProperty(ref _extensions, value);
        }

        private string? _extensionString;

        public string? ExtensionString
        {
            get => _extensionString;
            set => SetProperty(ref _extensionString, value);
        }

        private ExtensionClass? _selectedExt;

        public ExtensionClass? SelectedExt
        {
            get => _selectedExt;
            set => SetProperty(ref _selectedExt, value);
        }

        public BrowserWrapper Wrapper { get; set; }


        private bool _enableFileName;

        public bool EnableFileName
        {
            get => _enableFileName;
            set => SetProperty(ref _enableFileName, value);
        }

        private bool _enableFileType;

        public bool EnableFileType
        {
            get => _enableFileType;
            set => SetProperty(ref _enableFileType, value);
        }

        private DirectoryItem? _selectedFolderItem;
        public DirectoryItem? SelectedFolderItem
        {
            get => _selectedFolderItem;
            set => SetProperty(ref _selectedFolderItem , value);
        }

        private ObservableCollection<DirectoryItem> _directories;

        public ObservableCollection<DirectoryItem> Directories
        {
            get => _directories;
            set => SetProperty(ref _directories, value);
        }

        private string? _initialPath;

        public string? InitialPath
        {
            get => _initialPath;
            set => SetProperty(ref _initialPath, value);
        }

        private string? _selectedPath;

        public string? SelectedPath
        {
            get => _selectedPath;
            set => SetProperty(ref _selectedPath, value);
        }

        //public RelayCommand<object> TextClickCommand { get; set; }

        public RelayCommand LoadedCommand { get; set; }

        public RelayCommand<object> SelectedItemChangedCommand { get; set; }

        public RelayCommand OkCommand { get; set; }
        public RelayCommand SelectionChangedCommand { get; set; }


        //-----------------------------ctor--------------------------------------------------
        public FolderBrowserViewModel()
        {
            _directories = new ObservableCollection<DirectoryItem>();

            _extensions = new BindingList<ExtensionClass>();
            DialogMode = BrowserMode.FolderBrowser;
            Wrapper = new BrowserWrapper()
            {
                FileListName = "FileList"
            };
            Wrapper.PropertyChanged += OnWrapperChanged;
            Extensions = ExtensionClass.GetExtensionList();
            SelectedExt = Extensions[0];
            SelectedItemChangedCommand =
                new RelayCommand<object>(OnSelectedItemChanged);
            LoadedCommand = new RelayCommand(LoadDirectories);
            OkCommand = new RelayCommand(OnOk, CanExecuteOk);
            SelectionChangedCommand = new RelayCommand(OnSelectionChanged);
            PropertyChanged += OnPropertiesChanged;


        }

        private void OnPropertiesChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(SelectedExt))
                OnSelectionChanged();
        }

        private void OnSelectionChanged()
        {
            if(EnableFileName) return;
            if(SelectedFolderItem == null) return;
            var type = SelectedFolderItem.DirectoryType;
            var file = SelectedFolderItem.Name;
            if(string.IsNullOrEmpty(file)) return;

            if (SelectedFolderItem.DirectoryType == DirectoryType.File && !string.IsNullOrEmpty(SelectedPath))
            {
                SelectedPath = Directory.GetParent(SelectedPath)?.FullName;
            }
            SetupInitialPath(SelectedPath);
            if (type != DirectoryType.File)
                return;
            foreach (var extension in Extensions)
            {
                if (file.EndsWith(extension.Extension!) && extension == SelectedExt)
                {
                    SelectedFolderItem.IsExpanded = true;
                    if(string.IsNullOrEmpty(SelectedFolderItem.Tag)) continue;
                    var path = Path.Combine(SelectedFolderItem.Tag, file);
                    foreach (var item in SelectedFolderItem.Directories)
                    {
                        if (item.Tag == path)
                        {
                            item.IsSelected = true;
                            break;
                        }
                    }
                    break;
                }
            }
        }

        private void OnWrapperChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Wrapper.IsValid))
                OkCommand.RaiseCanExecuteChanged();
        }

        private bool CanExecuteOk()
        {
            if (EnableFileName)
                return (Wrapper.IsValid);
            return true;
        }

        private void OnOk()
        {
            //nothing here TODO:
        }

        private void OnSelectedItemChanged(object obj)
        {
            SelectedFolderItem = (DirectoryItem) obj;
            SelectedPath = SelectedFolderItem.Tag;
        }

        public void LoadDirectories()
        {
            if (InitialPath == null || !Directory.Exists(InitialPath))
            {
                InitialPath = Environment
                    .GetFolderPath(Environment.SpecialFolder.MyVideos);
            }
            Extensions = ExtensionClass.GetExtensionList(ExtensionString);
            SetupInitialPath(InitialPath);
        }

        private void SetupInitialPath(string? path)
        {
            if(string.IsNullOrEmpty(path)) return;
            ExtensionClass? ext = null;
            if (EnableFileType && !EnableFileName)
                ext = SelectedExt;
            if(ext == null) return;
            Directories = DirectoryItem.LoadLogicalDrivers(ext);
            var res = DirectoryItem.SetupInitialPath(Directories, ext, path);
            if (res != null)
                SelectedPath = res.Tag;
            
        }
    }
}
