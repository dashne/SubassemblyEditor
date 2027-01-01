using System.Windows;
using WPFLib.Common;

namespace NodeGraph.Nodes
{
    /// <summary>A kind of value that a pin gives or takes. An app can make its own.</summary>
    public sealed class PinType(string color, bool manyWires = false, params PinType[] alsoTakes)
    {
        public static PinType Number { get; } = new("#FFA53D");
        public static PinType Text { get; } = new("#5CB8FF", manyWires: true);
        public static PinType Boolean { get; } = new("#6EE787");

        public string Color { get; } = color;
        /// <summary>True when an input of this type keeps many wires.</summary>
        public bool ManyWires { get; } = manyWires;

        public bool Accepts(PinType from) => this == from || alsoTakes.Contains(from);
    }

    public class PinVm : ViewModelBase
    {
        private bool _isConnected;
        private Point _offset;
        private bool _isHidden;

        public PinVm(NodeVm node, bool isOutput = false, PinType? type = null)
        {
            Node = node;
            IsOutput = isOutput;
            _type = type ?? PinType.Number;
            node.PropertyChanged += (_, e) =>
            {
                // FlowInPoint changes when the node moves, and when its group folds
                if (e.PropertyName is nameof(NodeVm.FlowInPoint) or nameof(NodeVm.IsExpanded))
                {
                    OnPropertyChanged(nameof(Anchor));
                    OnPropertyChanged(nameof(Stub));
                }
            };
        }

        public NodeVm Node { get; }
        public bool IsOutput { get; }
        private PinType _type;
        public PinType Type
        {
            get => _type;
            set { SetProperty(ref _type, value); OnPropertyChanged(nameof(Color)); }
        }
        public string Color => Type.Color;

        public bool Accepts(PinType from) => Type.Accepts(from);
        public bool IsConnected { get => _isConnected; set => SetProperty(ref _isConnected, value); }
        public bool IsHidden { get => _isHidden; set => SetProperty(ref _isHidden, value); }

        private string _source = "";
        public string Source { get => _source; set => SetProperty(ref _source, value); }

        private PinType? _sourceType;
        public PinType? SourceType { get => _sourceType; set => SetProperty(ref _sourceType, value); }


        public Point Offset
        {
            get => _offset;
            set
            {
                SetProperty(ref _offset, value);
                OnPropertyChanged(nameof(Anchor));
                OnPropertyChanged(nameof(Stub));
            }
        }

        public Point Anchor => Node.FoldBox is { } box
            ? new(box.X + (IsOutput ? 239 : 1), box.Y + 45)
            : Node.IsExpanded
            ? new(Node.Location.X + Offset.X, Node.Location.Y + Offset.Y)
            : new(Node.Location.X + (IsOutput ? 239 : 1), Node.Location.Y + 18.5);

        /// <summary>The far end of the short wire to a node outside the open group.</summary>
        public Point Stub => new(Anchor.X + (IsOutput ? NodeVm.Stub : -NodeVm.Stub), Anchor.Y);

        private bool _isLiteral;
        public bool IsLiteral { get => _isLiteral; set => SetProperty(ref _isLiteral, value); }
    }
}