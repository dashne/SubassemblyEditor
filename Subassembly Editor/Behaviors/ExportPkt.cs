using Microsoft.Win32;
using Microsoft.Xaml.Behaviors;
using SEdit.Core;
using Subassembly_Editor.Vm;
using System.Windows;
using System.Windows.Controls;

namespace Subassembly_Editor.Behaviors
{
    /// <summary>Asks for a file name, exports, and tells the result.</summary>
    public class ExportPkt : Behavior<Button>
    {
        protected override void OnAttached() => AssociatedObject.Click += OnClick;
        protected override void OnDetaching() => AssociatedObject.Click -= OnClick;

        private void OnClick(object sender, RoutedEventArgs e)
        {
            if (AssociatedObject.DataContext is not SubassemblyEditorViewModel vm) return;

            var dialog = new SaveFileDialog
            {
                Filter = "Civil 3D subassembly (*.pkt)|*.pkt",
                // the file name is the tool name in Civil 3D
                FileName = vm.FilePath is { } path ? System.IO.Path.GetFileNameWithoutExtension(path) : "Subassembly"
            };
            if (dialog.ShowDialog() != true) return;

            try
            {
                MessageBox.Show(vm.Export(dialog.FileName), "Export");
            }
            catch (PktNotSupportedException ex)
            {
                MessageBox.Show(string.Join("\n", ex.Issues), "Cannot export yet");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Export failed");
            }
        }
    }
}