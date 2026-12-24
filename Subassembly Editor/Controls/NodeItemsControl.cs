using System.Windows;
using System.Windows.Controls;

namespace Subassembly_Editor.Controls
{
    public class NodeItemsControl : ItemsControl
    {
        protected override DependencyObject GetContainerForItemOverride() => new NodeContainer();

        protected override bool IsItemItsOwnContainerOverride(object item) => item is NodeContainer;

        public IEnumerable<NodeContainer> Containers =>
            Enumerable.Range(0, Items.Count)
                .Select(i => ItemContainerGenerator.ContainerFromIndex(i))
                .OfType<NodeContainer>();

        public void SelectOnly(NodeContainer target)
        {
            foreach (var c in Containers)
                c.SetCurrentValue(NodeContainer.IsSelectedProperty, c == target);
        }

        public void MoveSelected(Vector delta)
        {
            foreach (var c in Containers.Where(c => c.IsSelected))
                c.SetCurrentValue(NodeContainer.LocationProperty, c.Location + delta);
        }
    }
}
