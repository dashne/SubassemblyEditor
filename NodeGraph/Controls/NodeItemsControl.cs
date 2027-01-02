using NodeGraph.Editor;
using NodeGraph.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NodeGraph.Controls
{
    public class NodeItemsControl : ItemsControl
    {
        public static readonly DependencyProperty MovedCommandProperty =
            DependencyProperty.Register(nameof(MovedCommand), typeof(ICommand), typeof(NodeItemsControl));

        public ICommand? MovedCommand
        {
            get => (ICommand?)GetValue(MovedCommandProperty);
            set => SetValue(MovedCommandProperty, value);
        }

        public static readonly DependencyProperty DraggingCommandProperty =
            DependencyProperty.Register(nameof(DraggingCommand), typeof(ICommand), typeof(NodeItemsControl));

        public ICommand? DraggingCommand
        {
            get => (ICommand?)GetValue(DraggingCommandProperty);
            set => SetValue(DraggingCommandProperty, value);
        }

        public static readonly DependencyProperty ClickedCommandProperty =
            DependencyProperty.Register(nameof(ClickedCommand), typeof(ICommand), typeof(NodeItemsControl));

        public ICommand? ClickedCommand
        {
            get => (ICommand?)GetValue(ClickedCommandProperty);
            set => SetValue(ClickedCommandProperty, value);
        }

        protected override DependencyObject GetContainerForItemOverride() => new NodeContainer();

        protected override bool IsItemItsOwnContainerOverride(object item) => item is NodeContainer;

        public IEnumerable<NodeContainer> Containers =>
            Enumerable.Range(0, Items.Count)
                .Select(i => ItemContainerGenerator.ContainerFromIndex(i))
                .OfType<NodeContainer>();

        private NodeEditorViewModel? Editor => DataContext as NodeEditorViewModel;

        public void SelectOnly(NodeContainer target)
        {
            Editor?.ClearGroupSelection();
            foreach (var c in Containers)
                c.SetCurrentValue(NodeContainer.IsSelectedProperty, c == target);
        }

        public void MoveSelected(Vector delta)
        {
            // move the node, not its container: a value set on the container would stay there
            // and hide the place the editor gives the node afterwards (the snap to grid)
            foreach (var c in Containers.Where(c => c.IsSelected))
                if (c.DataContext is NodeVm node) node.Location += delta;
            Editor?.MoveSelectedGroups(delta);   // selected boxes go along
        }
    }
}