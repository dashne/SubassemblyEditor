using AcadCore.Services;

namespace WPFLib.Common
{
    public class DialogUI
    {
        private static IDialogService _dialogService = new DialogService();

        // Optional: lets you swap in a mock for testing, or a different impl later
        public static void SetDialogService(IDialogService service) => _dialogService = service;

        public static bool Confirm(string message, string title = "Confirm")
            => _dialogService.Confirm(message, title);

        public static void ShowInfo(string message, string title = "Info")
            => _dialogService.ShowInfo(message, title);

        public static void ShowError(string message, string title = "Error")
            => _dialogService.ShowError(message, title);
    }
}
