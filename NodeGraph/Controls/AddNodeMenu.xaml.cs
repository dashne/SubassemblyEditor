using NodeGraph.Editor;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace NodeGraph.Controls
{
    /// <summary>The right-click menu of the grid. Its rows come from the view model.
    /// The code here only moves the keyboard between the search box and the rows.</summary>
    public partial class AddNodeMenu : ContextMenu
    {
        public AddNodeMenu() => InitializeComponent();

        private TextBox? Search => Template.FindName("Search", this) as TextBox;

        // each time the menu opens: an empty search box with the cursor in it
        protected override void OnOpened(RoutedEventArgs e)
        {
            base.OnOpened(e);
            if (DataContext is NodeEditorViewModel editor) editor.MenuSearch = "";
            Dispatcher.BeginInvoke(() => Search?.Focus(), DispatcherPriority.Input);
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);
            if (Search is not { } box || DataContext is not NodeEditorViewModel editor) return;

            if (!box.IsKeyboardFocused)
            {
                // the mouse gave the keyboard to a row: typing goes back to the box
                bool typing = e.Key is >= Key.A and <= Key.Z or >= Key.D0 and <= Key.D9 or Key.Back;
                if (typing && (Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Alt)) == 0) box.Focus();
            }
            else if (e.Key == Key.Enter)   // take the first node found
            {
                e.Handled = true;
                if (editor.MenuSearch.Trim().Length == 0) return;
                if (editor.MenuEntries.FirstOrDefault(x => x.IsEnabled && x.Command != null) is not { } first) return;
                IsOpen = false;
                first.Command!.Execute(first.Parameter);
            }
            else if (e.Key == Key.Down && ItemContainerGenerator.ContainerFromIndex(0) is MenuItem row)
            {
                e.Handled = true;
                row.Focus();
            }
        }
    }
}