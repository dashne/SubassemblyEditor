using Microsoft.Win32;
using WPFLib.Utilities;

namespace WPFLib.Common
{
    public class ViewModelBase : Bindable
    {
        public Action? ShowModalWindowAction { get; set; }
        public Action? ShowModelessWindowAction { get; set; }
        public Action? HideAction { get; set; }
        public Action? CloseAction { get; set; }

        public void ModalRun(Action? action)
        {
            HideAction?.Invoke();
            try
            {
                action?.Invoke();
            }
            catch
            {
                // ignored
            }
            finally
            {
                ShowModalWindowAction?.Invoke();
            }
        }
        public void ModelessRun(Action? action)
        {
            HideAction?.Invoke();
            try
            {
                action?.Invoke();
            }
            catch
            {
                // ignored
            }
            finally
            {
                ShowModelessWindowAction?.Invoke();
            }
        }

        public string? ShowSaveFile(List<string> extensions, string defaultFileName = "file",
            string title = "Save File")
        {
            return Utils.ShowSaveFile(extensions, defaultFileName, title);
        }

        public string? ShowOpenFile(List<string> extensions, string title = "Open File")
        {
            return Utils.ShowOpenFile(extensions, title);
        }

        public string? OpenFolder(string title = "Select a Folder")
        {
            return Utils.ShowOpenFolder(title);
        }
        public void Close()
        {
            CloseAction?.Invoke();
        }
    }
}
