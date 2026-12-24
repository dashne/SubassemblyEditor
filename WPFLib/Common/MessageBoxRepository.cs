using System.Windows;
using WPFLib.Interfaces;

namespace WPFLib.Common
{
    public class MessageBoxRepository:IMessageBox
    {
        public MyDialogResult ShowMessageBox(string message, string title)
        {
            var res = MessageBox.Show(message,title,MessageBoxButton.YesNo);
            return res == MessageBoxResult.Yes 
                ? MyDialogResult.Yes 
                : MyDialogResult.No;
        }
    }
}
