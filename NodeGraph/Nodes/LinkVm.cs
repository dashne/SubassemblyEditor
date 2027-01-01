using WPFLib.Common;

namespace NodeGraph.Nodes
{
    public class LinkVm(NodeVm from, NodeVm to, bool isNo = false) : ViewModelBase
    {
        private bool _isHighlighted, _isDimmed;

        public NodeVm From { get; } = from;
        public NodeVm To { get; } = to;
        public bool IsNo { get; } = isNo;
        public bool IsHighlighted { get => _isHighlighted; set => SetProperty(ref _isHighlighted, value); }
        public bool IsDimmed { get => _isDimmed; set => SetProperty(ref _isDimmed, value); }
        /// <summary>Not drawn: both ends are in one box, or both are outside the open group.</summary>
        public bool IsInFold => (From.IsOutside && To.IsOutside) || (From.FoldedIn != null && From.FoldedIn == To.FoldedIn);
        public void RefreshFold() => OnPropertyChanged(nameof(IsInFold));

        // the ends as they are drawn
        public System.Windows.Point Start => From.IsOutside ? To.StubIn : IsNo ? From.FlowNoPoint : From.FlowOutPoint;
        public System.Windows.Point End => !To.IsOutside ? To.FlowInPoint : IsNo ? From.StubNo : From.StubOut;

        private bool _isDropTarget;   // a dragged node is over this wire
        public bool IsDropTarget { get => _isDropTarget; set => SetProperty(ref _isDropTarget, value); }
        private bool _isSkipped;   // the debugger took the other path
        public bool IsSkipped { get => _isSkipped; set => SetProperty(ref _isSkipped, value); }
        private bool _isTaken;
        public bool IsTaken { get => _isTaken; set => SetProperty(ref _isTaken, value); }
    }
}