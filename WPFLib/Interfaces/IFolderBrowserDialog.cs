using WPFLib.Common;

namespace WPFLib.Interfaces
{
    public interface IFolderBrowserDialog
    {
        DialogResultOkCancel ShowFolderBrowser(string? initialPath,out string? result);
        DialogResultOkCancel ShowFolderBrowser(string? initialPath,string ext, out string? result,out string? fileName);
        DialogResultOkCancel ShowFolderBrowser(string? initialPath, string ext, out string? result);
    }
}