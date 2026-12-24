using WPFLib.Common;
using WPFLib.CustomControls;
using WPFLib.Interfaces;

namespace WPFLib.ObjectClasses
{
    public class FolderBrowserDialog : IFolderBrowserDialog
    {
        public DialogResultOkCancel ShowFolderBrowser(string? initialPath, out string? result)
        {
            result = string.Empty;
            var d = new FolderBrowser();
            if (initialPath != null)
                d.Vm.InitialPath = initialPath;
            var res = d.ShowDialog();
            if (res == true && d.Vm.SelectedPath != null)
            {
                result = d.Vm.SelectedPath;
                return DialogResultOkCancel.Ok;
            }

            return DialogResultOkCancel.Cancel;
        }

        public DialogResultOkCancel ShowFolderBrowser(string? initialPath, string ext, out string? result, out string? fileName)
        {
            result = string.Empty;

            fileName = "file.txt";
            var d = new FolderBrowser();
            if (initialPath != null)
                d.Vm.InitialPath = initialPath;
            d.Vm.ExtensionString = ext;
            d.Vm.DialogMode = BrowserMode.SavingFileDialog;
            var res = d.ShowDialog();
            if (res == true && d.Vm.SelectedPath != null)
            {
                result = d.Vm.SelectedPath;
                fileName = d.Vm.Wrapper.FileListName + d.Vm.SelectedExt?.Extension;
                return DialogResultOkCancel.Ok;
            }

            return DialogResultOkCancel.Cancel;
        }

        public DialogResultOkCancel ShowFolderBrowser(string? initialPath, string ext, out string? result)
        {
            result = null;
            var d = new FolderBrowser();
            if (initialPath != null)
                d.Vm.InitialPath = initialPath;
            d.Vm.ExtensionString = ext;
            d.Vm.DialogMode = BrowserMode.OpenFileDialog;
            var res = d.ShowDialog();
            if (res == true && d.Vm.SelectedPath != null)
            {
                result = d.Vm.SelectedPath;
                result = d.Vm.SelectedPath;
                return DialogResultOkCancel.Ok;
            }

            return DialogResultOkCancel.Cancel;
        }
    }
}