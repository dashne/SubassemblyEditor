using WPFLib.Common;

namespace Subassembly_Editor.Nodes.Vm
{
    public class LinkVm(NodeVm from, NodeVm to, bool isNo = false) : ViewModelBase
    {
        private bool _isHighlighted, _isDimmed;

        public NodeVm From { get; } = from;
        public NodeVm To { get; } = to;
        public bool IsNo { get; } = isNo;
        public bool IsHighlighted { get => _isHighlighted; set => SetProperty(ref _isHighlighted, value); }
        public bool IsDimmed { get => _isDimmed; set => SetProperty(ref _isDimmed, value); }
        private bool _isDropTarget;   // a dragged node is over this wire
        public bool IsDropTarget { get => _isDropTarget; set => SetProperty(ref _isDropTarget, value); }
        private bool _isSkipped;   // the debugger took the other path
        public bool IsSkipped { get => _isSkipped; set => SetProperty(ref _isSkipped, value); }
        private bool _isTaken;
        public bool IsTaken { get => _isTaken; set => SetProperty(ref _isTaken, value); }
    }
}