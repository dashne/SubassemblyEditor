using System.ComponentModel;
using System.IO;
using WPFLib.Common;
using WPFLib.Interfaces;
using WPFLib.ObjectClasses;
using Assembly = System.Reflection.Assembly;

namespace WPFLib.CustomControls
{
    public class PfCreatorViewModel : ViewModelBase
    {
        private BindingList<FolderItem> _folders;

        public BindingList<FolderItem> Folders
        {
            get => _folders;
            set => SetProperty(ref _folders, value);
        }

        private string? _folderName;

        public string? FolderName
        {
            get => _folderName;
            set => SetProperty(ref _folderName, value);
        }

        private bool _isSaveSettingsSelected;

        public bool IsSaveSettingSelected
        {
            get => _isSaveSettingsSelected;
            set => SetProperty(ref _isSaveSettingsSelected, value);
        }

        private bool _isCreateProjectDirectoryChecked;

        public bool IsCreateProjectDirectoryChecked
        {
            get => _isCreateProjectDirectoryChecked;
            set => SetProperty(ref _isCreateProjectDirectoryChecked, value);
        }

        private string? _projectName;

        public string? ProjectName
        {
            get => _projectName;
            set => SetProperty(ref _projectName, value);
        }

        private string? _projectPath;

        public string? ProjectPath
        {
            get => _projectPath;
            set => SetProperty(ref _projectPath, value);
        }
       
        private int _selectedFolderIndex;

        public int SelectedFolderIndex
        {
            get => _selectedFolderIndex;
            set => SetProperty(ref _selectedFolderIndex, value);
        }

        private string? _errorMessages;

        public string? ErrorMessages
        {
            get => _errorMessages;
            set => SetProperty(ref _errorMessages, value);
        }

        public IFolderBrowserDialog FolderDialogBrowser { get; set; }

        public RelayCommand ApplyCommand { get; private set; }
        
        public RelayCommand ResetCommand { get; private set; }
        public RelayCommand BrowseCommand { get; private set; }
        public RelayCommand DeleteCommand { get; private set; }
        public RelayCommand DeleteAllCommand { get; private set; }
        public RelayCommand AddCommand { get; private set; }
        public RelayCommand EditCommand { get; private set; }
        public RelayCommand SaveListCommand { get; private set; }
        public RelayCommand OpenListCommand { get; private set; }


        public PfCreatorViewModel()
        {
            _folders = new BindingList<FolderItem>();
            FolderDialogBrowser = new FolderBrowserDialog();
            ApplyCommand = new RelayCommand(OnApply, CanApply);
            
            ResetCommand = new RelayCommand(OnReset);
            BrowseCommand = new RelayCommand(OnBrowse);
            SaveListCommand = new RelayCommand(OnSaveList);
            OpenListCommand = new RelayCommand(OnOpenList);
            DeleteCommand = new RelayCommand(OnDelete);
            DeleteAllCommand = new RelayCommand(OnDeleteAll);
            AddCommand = new RelayCommand(OnAdd,CanAdd);
            EditCommand = new RelayCommand(OnEdit,CanEdit);
            Folders = new BindingList<FolderItem>();
            
            Initialize();
            //CheckedList = new CheckedListBoxViewModel(Folders);
            Folders.ListChanged += FolderItemsOnCollectionChanged;
            PropertyChanged += OnPropertiesChanged;
            //CheckedList.PropertyChanged += OnCheckedListPropertiesChanged;
            //Folders.ListChanged += OnCheckedListPropertiesChanged;
        }

        private bool CanEdit()
        {
            //return CheckedList.SelectedIndex > -1 && !string.IsNullOrEmpty(FolderName);
            return SelectedFolderIndex > -1 && !string.IsNullOrEmpty(FolderName);
        }

        private void OnPropertiesChanged(object? sender, PropertyChangedEventArgs e)
        {
            if(e.PropertyName is nameof(ErrorMessages)) return;
            InvalidateCommand();
        }

        private bool CanAdd()
        {
            return !string.IsNullOrEmpty(FolderName);
        }

        private void OnOpenList()
        {
            string? res;
            var exts = "Text File,(.txt)|Folder List,(.frl)";
            var currentDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (currentDirectory == null) return;
            var dr = FolderDialogBrowser.ShowFolderBrowser(currentDirectory, exts, out res);
            if (dr == DialogResultOkCancel.Ok)
                OpenFolderList(res);
        }

        private void OpenFolderList(string? res)
        {
            if (!File.Exists(res))
            {
                ErrorMessages = "You selected wrong file or you selected a folder instead of file";
                return;
            }
            try
            {
                LoadSettingsFromSettingFile(res);
            }
            catch (IOException ex)
            {
                ErrorMessages = ex.Message;
            }
        }

        private void OnSaveList()
        {
            var list = Folders.Count;
            if (list == 0)
            {
                ErrorMessages = "There is No Folder in the list\n";
                return;
            }
            string? res;
            string? name;
            var exts = "Text File,(.txt)|Folder List,(.frl)";
            var currentDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (currentDirectory == null) return;
            DialogResultOkCancel dr = FolderDialogBrowser.ShowFolderBrowser(currentDirectory, exts, out res, out name);
            if (dr == DialogResultOkCancel.Ok)
                SaveFolderList(res, name);
        }

        private void SaveFolderList(string? res, string? name)
        {
            if (res == null) return;
            if (name == null) return;
            var path = Path.Combine(res, name);
            try
            {
                MakeSettingsFile(path);
            }
            catch (IOException ex)
            {
                ErrorMessages = ex.Message;
            }
        }

        private void OnEdit()
        {
            ErrorMessages = string.Empty;
            var d = Folders.Where(r => r.Name != null && r.Name.Equals(FolderName))
                .Select(r => r).ToList();
            if (d.Count > 0)
                ErrorMessages += "The Same Folder Name Exists,Please Specify another One\n";
            //else if (CheckedList.SelectedIndex < 0)
            else if (SelectedFolderIndex < 0)
                ErrorMessages += "Please Select an Item from the Folder List\n";
            else if (string.IsNullOrEmpty(FolderName))
                ErrorMessages += "Please enter Folder Name in the Text Selection Field To Edit it\n";
            else
                //Folders[CheckedList.SelectedIndex].Name = FolderName;
                Folders[SelectedFolderIndex].Name = FolderName;
        }

        public void OnAdd()
        {
            ErrorMessages = string.Empty;
            var d = Folders.Where(r => r.Name != null && r.Name.Equals(FolderName))
                .Select(r => r).ToList();
            if (d.Count > 0)
                ErrorMessages += "The Same Folder Name Exists,Please Specify another One\n";
            else if (string.IsNullOrEmpty(FolderName))
                ErrorMessages += "Please enter Folder Name in the Text Selection Field To Insert it\n";
            else
                Folders.Add(new FolderItem()
                {
                    Name = FolderName,
                    IsChecked = true
                });
        }

        private void OnDeleteAll()
        {
            Folders.Clear();
        }

        private void OnDelete()
        {
            ErrorMessages = string.Empty;
            if (SelectedFolderIndex < 0)
                ErrorMessages += "Please Select an Item from the Folder List\n";
            else
                Folders.RemoveAt(SelectedFolderIndex);
        }

        private void FolderItemsOnCollectionChanged(object? sender, ListChangedEventArgs listChangedEventArgs)
        {
            InvalidateCommand();
        }

        private void InvalidateCommand()
        {
            ApplyCommand.RaiseCanExecuteChanged();
            AddCommand.RaiseCanExecuteChanged();
            EditCommand.RaiseCanExecuteChanged();
        }

        private void OnBrowse()
        {
            // string? res;
            // DialogResultOkCancel dr = FolderDialogBrowser.ShowFolderBrowser(ProjectPath, out res);
            // if (dr == DialogResultOkCancel.Ok)
            // {
            //     ProjectPath = res;
            // }

            var res = OpenFolder();
            if(string.IsNullOrEmpty(res)) return;

            ProjectPath = res;
        }

        private void OnReset()
        {
            IsCreateProjectDirectoryChecked = true;
            IsSaveSettingSelected = true;
            ProjectName = "Project01";
            ProjectPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            Folders = GetDefaultFolderList();
            MakeSettingsFile();
        }

        public void Initialize()
        {
            string? path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (path == null) return;
            var full = Path.Combine(path, "Settings.fl");
            if (File.Exists(full))
                LoadSettingsFromSettingFile(full);
            else
                OnReset();
        }

        private void LoadSettingsFromSettingFile(string? full)
        {
            try
            {
                Folders.Clear();
                int i = 0;
                if (full == null) return;
                StreamReader reader = new StreamReader(full);
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    
                    //if(line.StartsWith("mainDirectory")) continue;
                    if (string.IsNullOrEmpty(line))
                    {
                        OnReset();
                        return;
                    }
                    string?[] splitted = line.Split('>');
                    if (splitted.Length != 2)
                    {
                        OnReset();
                        return;
                    }
                    if (string.IsNullOrEmpty(splitted[0]) ||
                        string.IsNullOrEmpty(splitted[1]))
                    {
                        OnReset();
                        return;
                    }

                    if (i == 0)
                    {
                        //just let run this empty condition to increae i variable at end
                    }
                    else if (i == 1)
                    {
                        if (!Directory.Exists(splitted[1]))
                        {
                            OnReset();
                            return;
                        }

                        ProjectName = splitted[0];
                        ProjectPath = splitted[1];
                    }
                    else if (splitted[0]!.Equals(nameof(IsCreateProjectDirectoryChecked)))
                        IsCreateProjectDirectoryChecked = splitted[1]!.Equals("1");
                    else if (splitted[0]!.Equals(nameof(IsSaveSettingSelected)))
                        IsSaveSettingSelected = splitted[1]!.Equals("1");
                    else
                    {
                        bool ischecked = splitted[1]!.Equals("1");
                        Folders.Add(new FolderItem()
                        {
                            IsChecked = ischecked,
                            Name = splitted[0]
                        });
                    }
                    i++;

                }
            }
            catch (Exception)
            {
                OnReset();
            }
        }

        private void MakeSettingsFile(string? customPath = null)
        {
            try
            {
                string? path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                if (path != null)
                {
                    var fullPath = Path.Combine(path, "Settings.fl");
                    if (customPath != null)
                    {
                        var fo = new FileInfo(customPath);
                        if (Directory.Exists(fo.DirectoryName))
                        {
                            fullPath = customPath;
                        }
                    }
                    var writer = new StreamWriter(fullPath);
                    //some title
                    writer.WriteLine("mainDirectory>:");
                    //project name and its path
                    writer.WriteLine(ProjectName + ">" + ProjectPath);
                
                    foreach (var item in Folders)
                        if (item.IsChecked)
                            writer.WriteLine(item.Name + ">" + "1");
                        else
                            writer.WriteLine(item.Name + ">" + "0");
                    if (IsCreateProjectDirectoryChecked)
                        writer.WriteLine(nameof(IsCreateProjectDirectoryChecked) + ">" + "1");
                    else
                        writer.WriteLine(nameof(IsCreateProjectDirectoryChecked) + ">" + "0");
                    if (IsSaveSettingSelected)
                        writer.WriteLine(nameof(IsSaveSettingSelected) + ">" + "1");
                    else
                        writer.WriteLine(nameof(IsSaveSettingSelected) + ">" + "0");
                    writer.Close();
                }
            }
            catch (Exception)
            {
                //
            }
        }

        private BindingList<FolderItem> GetDefaultFolderList()
        {
            
            var res = new BindingList<FolderItem>();
            res.Insert(0, new FolderItem() { Name = "SurveyData", IsChecked = true });
            res.Insert(1, new FolderItem() { Name = "Block", IsChecked      = true });
            res.Insert(2, new FolderItem() { Name = "Acad", IsChecked       = true });
            res.Insert(3, new FolderItem() { Name = "C3Ddwg", IsChecked     = true });
            res.Insert(4, new FolderItem() { Name = "Sets", IsChecked       = true });
            res.Insert(5, new FolderItem() { Name = "Pdfs", IsChecked       = true });
            res.Insert(6, new FolderItem() { Name = "Xlsx", IsChecked       = true });
            res.Insert(7, new FolderItem() { Name = "Xml", IsChecked        = true });
            res.Insert(8, new FolderItem() { Name = "Package", IsChecked    = true });
            res.Insert(9, new FolderItem() { Name = "Culvert", IsChecked    = true });
            return res;
        }
        private bool CanApply()
        {
            ErrorMessages = string.Empty;
            var d = Folders
                .Where(r => r.IsChecked)
                .Select(r => r)
                .ToList();
            if (d.Count == 0)
                ErrorMessages += "Nothing Selected from the folder List\n";
            if (IsCreateProjectDirectoryChecked && string.IsNullOrEmpty(ProjectName))
                ErrorMessages += "Project Name is Required or Uncheck Create Project Directory\n";
            if (string.IsNullOrEmpty(ProjectPath))
                ErrorMessages += "Path is Required\n";
            return string.IsNullOrEmpty(ErrorMessages);
        }

        private void OnApply()
        {
            string? thePath = ProjectPath;
            if (IsCreateProjectDirectoryChecked)
                if (thePath != null)
                    if (ProjectName != null)
                        thePath = Path.Combine(thePath, ProjectName);
            if (!Directory.Exists(thePath))
                try
                {
                    if (thePath != null) Directory.CreateDirectory(thePath);
                }
                catch (IOException ex)
                {
                    ErrorMessages = ex.Message;
                    return;
                }
            var folders = Folders
                .Where(r => r.IsChecked)
                .Select(r => r)
                .Distinct()
                .ToList();
            foreach (var item in folders)
                try
                {
                    if (thePath != null)
                    {
                        var iPath = Path.Combine(thePath, item.Name!);
                        Directory.CreateDirectory(iPath);
                    }
                }
                catch (IOException ex)
                {
                    ErrorMessages = ex.Message;
                    return;
                }
            if (IsSaveSettingSelected)
                MakeSettingsFile();
        }
    }
}
