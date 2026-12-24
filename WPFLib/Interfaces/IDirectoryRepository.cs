using System.Collections.ObjectModel;
using WPFLib.ObjectClasses;

namespace WPFLib.Interfaces
{
    public interface IDirectoryRepository
    {
        ObservableCollection<DirectoryItem> LoadLogicalDrivers();
        string? SetUpInitialPath(DirectoryItem directoryItem,string path);
        void ExpandDirectory(DirectoryItem b);
    }
}
