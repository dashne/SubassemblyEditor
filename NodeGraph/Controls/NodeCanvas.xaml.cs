using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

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

        public NodeCanvas() => InitializeComponent();
    }
}
