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
            if (Keyboard.Modifiers != ModifierKeys.Control || e.Key is not (Key.S or Key.O)) return;
            e.Handled = true;

            const string filter = "Subassembly graph (*.sagraph)|*.sagraph";
            try
            {
                if (e.Key == Key.O)
                {
                    var open = new OpenFileDialog { Filter = filter };
                    if (open.ShowDialog() == true) vm.Load(open.FileName);
                    return;
                }

                var path = vm.FilePath;
                if (path is null)   // ask only the first time
                {
                    var save = new SaveFileDialog { Filter = filter };
                    if (save.ShowDialog() != true) return;
                    path = save.FileName;
                }
                vm.Save(path);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "File error"); }
        }
    }
}