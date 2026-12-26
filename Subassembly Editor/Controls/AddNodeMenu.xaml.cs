using System.Windows;
using System.Windows.Controls;

namespace Subassembly_Editor.Controls
{
    public partial class AddNodeMenu : UserControl
    {
        public AddNodeMenu() => InitializeComponent();

        // a normal button does not close the menu, so we close it here
        private void OnItemClick(object sender, RoutedEventArgs e)
        {
            if (TemplatedParent is ContextMenu menu) menu.IsOpen = false;
        }
    }
}