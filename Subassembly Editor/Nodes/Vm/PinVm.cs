using System.Windows;
using WPFLib.Common;

namespace Subassembly_Editor.Nodes.Vm
{
    public enum PinType { Number, Point, Link, Text, Element, Boolean, PointOrText }

    public class PinVm : ViewModelBase
    {
        private bool _isConnected;
        private Point _offset;
        private bool _isHidden;

        public PinVm(NodeVm node, bool isOutput = false, PinType type = PinType.Number)
        {
            Node = node;
            IsOutput = isOutput;
            Type = type;
            node.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(NodeVm.Location) or nameof(NodeVm.IsExpanded))
                    OnPropertyChanged(nameof(Anchor));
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
        public string Color => Type switch
        {
            PinType.Number => "#FFA53D",
            PinType.Text => "#5CB8FF",
            PinType.Boolean => "#6EE787",
            _ => "#B98CFF"
        };

        public bool Accepts(PinType from) => Type == from
                                             || (Type == PinType.Element && from is PinType.Point or PinType.Link)
                                             || (Type == PinType.PointOrText && from is PinType.Point or PinType.Text);
        public bool IsConnected { get => _isConnected; set => SetProperty(ref _isConnected, value); }
        public bool IsHidden { get => _isHidden; set => SetProperty(ref _isHidden, value); }

        private string _source = "";
        public string Source { get => _source; set => SetProperty(ref _source, value); }

        private PinType? _sourceType;
        public PinType? SourceType { get => _sourceType; set => SetProperty(ref _sourceType, value); }
        

        public Point Offset
        {
            get => _offset;
            set { SetProperty(ref _offset, value); OnPropertyChanged(nameof(Anchor)); }
        }

        public Point Anchor => Node.IsExpanded
            ? new(Node.Location.X + Offset.X, Node.Location.Y + Offset.Y)
            : new(Node.Location.X + (IsOutput ? 239 : 1), Node.Location.Y + 18.5);

        private bool _isLiteral;
        public bool IsLiteral { get => _isLiteral; set => SetProperty(ref _isLiteral, value); }
    }
}