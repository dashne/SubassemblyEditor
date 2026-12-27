using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Subassembly_Editor.View
{
    /// <summary>
    /// Interaction logic for PreviewSettingsWindow.xaml
    /// </summary>
    public partial class PreviewSettingsWindow
    {
        public PreviewSettingsWindow()
        {
            InitializeComponent();
        }

        // closing the window also saves the box you were typing in
        protected override void OnClosing(CancelEventArgs e)
        {
            if (Keyboard.FocusedElement is TextBox box)
                box.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            base.OnClosing(e);
        }
    }
}
