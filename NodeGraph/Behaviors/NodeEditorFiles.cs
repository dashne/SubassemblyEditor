using NodeGraph.Editor;
using Microsoft.Win32;
using Microsoft.Xaml.Behaviors;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace NodeGraph.Behaviors
{
    public class NodeEditorFiles : Behavior<FrameworkElement>
    {
        /// <summary>The file type of the open and save dialogs.</summary>
        public static readonly DependencyProperty FilterProperty = DependencyProperty.Register(
            nameof(Filter), typeof(string), typeof(NodeEditorFiles),
            new PropertyMetadata("Node graph (*.graph)|*.graph"));

        public string Filter
        {
            get => (string)GetValue(FilterProperty);
            set => SetValue(FilterProperty, value);
        }

        private Window? _window;

        private NodeEditorViewModel? Vm => AssociatedObject.DataContext as NodeEditorViewModel;

        protected override void OnAttached()
        {
            AssociatedObject.PreviewKeyDown += OnKey;
            AssociatedObject.Loaded += OnLoaded;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.PreviewKeyDown -= OnKey;
            AssociatedObject.Loaded -= OnLoaded;
            if (_window != null) _window.Closing -= OnClosing;
        }

        // the window exists only after loading
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (_window != null) _window.Closing -= OnClosing;
            _window = Window.GetWindow(AssociatedObject);
            if (_window != null) _window.Closing += OnClosing;
        }

        private void OnClosing(object? sender, CancelEventArgs e)
        {
            if (Vm is { } vm && !CanLeave(vm)) e.Cancel = true;
        }

        private void OnKey(object sender, KeyEventArgs e)
        {
            if (Vm is not { } vm || !Keyboard.Modifiers.HasFlag(ModifierKeys.Control)) return;

            if (e.Key == Key.S)
                Save(vm, askName: Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
            else if (e.Key == Key.N)
            {
                if (CanLeave(vm)) vm.New();
            }
            else if (e.Key == Key.O)
                Open(vm);
            else
                return;

            e.Handled = true;
        }

        // true = we can go on: nothing to lose, saved, or the user said No
        private bool CanLeave(NodeEditorViewModel vm)
        {
            if (!vm.IsModified) return true;

            var answer = MessageBox.Show("Save your changes?", "Unsaved changes", MessageBoxButton.YesNoCancel);
            if (answer == MessageBoxResult.Cancel) return false;
            return answer == MessageBoxResult.No || Save(vm, askName: false);
        }

        private bool Save(NodeEditorViewModel vm, bool askName)
        {
            var path = askName ? null : vm.FilePath;
            if (path is null)
            {
                var dialog = new SaveFileDialog { Filter = Filter };
                if (dialog.ShowDialog() != true) return false;
                path = dialog.FileName;
            }

            try { vm.Save(path); return true; }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Save failed"); return false; }
        }

        private void Open(NodeEditorViewModel vm)
        {
            if (!CanLeave(vm)) return;

            var dialog = new OpenFileDialog { Filter = Filter };
            if (dialog.ShowDialog() != true) return;

            try { vm.Load(dialog.FileName); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Open failed"); }
        }
    }
}