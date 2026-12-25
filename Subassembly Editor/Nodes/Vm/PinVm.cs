using System.Windows;
using WPFLib.Common;

namespace Subassembly_Editor.Nodes.Vm
{
    public class PinVm : ViewModelBase
    {
        private bool _isConnected;
        private Point _offset;
        private bool _isHidden;

        public PinVm(NodeVm node, bool isOutput = false)
        {
            Node = node;
            IsOutput = isOutput;
            node.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(NodeVm.Location) or nameof(NodeVm.IsExpanded))
                    OnPropertyChanged(nameof(Anchor));
            };
        }

        public NodeVm Node { get; }
        public bool IsOutput { get; }
        public bool IsConnected { get => _isConnected; set => SetProperty(ref _isConnected, value); }

        // true when the Type hides this pin's row
        public bool IsHidden { get => _isHidden; set => SetProperty(ref _isHidden, value); }

        // position inside the node, measured by the view
        public Point Offset
        {
            get => _offset;
            set { SetProperty(ref _offset, value); OnPropertyChanged(nameof(Anchor)); }
        }

        // position on the canvas; a collapsed node uses its header edge
        public Point Anchor => Node.IsExpanded
            ? new(Node.Location.X + Offset.X, Node.Location.Y + Offset.Y)
            : new(Node.Location.X + (IsOutput ? 239 : 1), Node.Location.Y + 18.5);
    }
}