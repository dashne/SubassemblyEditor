using Microsoft.Win32;
using Microsoft.Xaml.Behaviors;
using Subassembly_Editor.Vm;
using System.Windows;
using System.Windows.Input;

namespace Subassembly_Editor.Behaviors
{
    public class NodeEditorFiles : Behavior<FrameworkElement>
    {
        protected override void OnAttached() => AssociatedObject.PreviewKeyDown += OnKey;
        protected override void OnDetaching() => AssociatedObject.PreviewKeyDown -= OnKey;

        private void OnKey(object sender, KeyEventArgs e)
        {
            if (AssociatedObject.DataContext is not NodeEditorViewModel vm) return;
            if (Keyboard.Modifiers != ModifierKeys.Control || e.Key != Key.S) return;
            e.Handled = true;

            var path = vm.FilePath;
            if (path is null)   // ask only the first time
            {
                var dialog = new SaveFileDialog { Filter = "Subassembly graph (*.sagraph)|*.sagraph" };
                if (dialog.ShowDialog() != true) return;
                path = dialog.FileName;
            }

            try { vm.Save(path); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Save failed"); }
        }
    }
}