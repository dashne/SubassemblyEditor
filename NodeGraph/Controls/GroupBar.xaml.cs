using System.Windows.Controls;
using System.Windows.Input;

namespace NodeGraph.Controls
{
    public partial class GroupBar : UserControl
    {
        public GroupBar() => InitializeComponent();

        // Enter keeps the new name
        private void OnTitleKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            ((TextBox)sender).GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            e.Handled = true;
        }
    }
}