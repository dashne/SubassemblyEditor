using WPFLib.Common;

namespace WPFLib.Interfaces
{
    public interface IMessageBox
    {
        MyDialogResult ShowMessageBox(string message, string title);
    }

}