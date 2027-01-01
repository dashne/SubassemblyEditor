using NodeGraph.Editor;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace NodeGraph.Controls
{
    public partial class NodeCanvas : UserControl
    {
        /// <summary>A node was clicked (not dragged); the parameter is its view model.</summary>
        public static readonly DependencyProperty NodeClickedCommandProperty = DependencyProperty.Register(
            nameof(NodeClickedCommand), typeof(ICommand), typeof(NodeCanvas));

        public ICommand? NodeClickedCommand
        {
            get => (ICommand?)GetValue(NodeClickedCommandProperty);
            set => SetValue(NodeClickedCommandProperty, value);
        }

        /// <summary>The file type of Ctrl+O and Ctrl+S.</summary>
        public static readonly DependencyProperty FileFilterProperty = DependencyProperty.Register(
            nameof(FileFilter), typeof(string), typeof(NodeCanvas),
            new PropertyMetadata("Node graph (*.graph)|*.graph"));

        public string FileFilter
        {
            get => (string)GetValue(FileFilterProperty);
            set => SetValue(FileFilterProperty, value);
        }

        public NodeCanvas()
        {
            InitializeComponent();
            DataContextChanged += (_, e) =>
            {
                AddNodeViews();
                if (e.OldValue is NodeEditorViewModel old) old.PageChanged -= TakeKeyboard;
                if (e.NewValue is NodeEditorViewModel editor) editor.PageChanged += TakeKeyboard;
            };
        }

        // what had the keyboard may be gone with the old page
        private void TakeKeyboard() => Dispatcher.BeginInvoke(() => Surface.Focus(), DispatcherPriority.Input);

        // one DataTemplate for each node type that names its view
        private void AddNodeViews()
        {
            if (DataContext is not NodeEditorViewModel editor) return;

            foreach (var kind in editor.MenuKinds)
            {
                if (kind.View is not { } view) continue;
                var node = kind.Create().GetType();
                Resources[new DataTemplateKey(node)] =
                    new DataTemplate(node) { VisualTree = new FrameworkElementFactory(view) };
            }
        }
    }
}