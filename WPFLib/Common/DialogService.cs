using System.Windows;

namespace AcadCore.Services
{
    public class DialogService : IDialogService
    {
        public bool Confirm(string message, string title)
        {
            return MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning)
                   == MessageBoxResult.Yes;
        }

        public void ShowInfo(string message, string title)
        {
            MessageBox.Show(message, title,
                MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        public void ShowError(string message, string title)
        {
            MessageBox.Show(message, title,
                MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }
}
