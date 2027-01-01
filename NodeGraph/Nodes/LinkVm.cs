using WPFLib.Common;

namespace NodeGraph.Nodes
{
    public class LinkVm : ViewModelBase
    {
        private bool _isHighlighted, _isDimmed;

        public LinkVm(NodeVm from, NodeVm to, int output = 0)
        {
            (From, To, Output) = (from, to, output);
            from.PropertyChanged += OnEndMoved;
            to.PropertyChanged += OnEndMoved;
        }

        public NodeVm From { get; }
        public NodeVm To { get; }
        /// <summary>Which output of From: 0 is the first one.</summary>
        public int Output { get; }
        public bool IsNo => Output == 1;   // the "False" wire of a Decision
        public bool IsHighlighted { get => _isHighlighted; set => SetProperty(ref _isHighlighted, value); }
        public bool IsDimmed { get => _isDimmed; set => SetProperty(ref _isDimmed, value); }
        /// <summary>Not drawn: both ends are in one box, or both are outside the open group.</summary>
        public bool IsInFold => (From.IsOutside && To.IsOutside) || (From.FoldedIn != null && From.FoldedIn == To.FoldedIn);
        public void RefreshFold() => OnPropertyChanged(nameof(IsInFold));

        // the ends as they are drawn
        public System.Windows.Point Start => From.IsOutside ? To.StubIn : From.OutPoint(Output);
        public System.Windows.Point End => To.IsOutside ? From.StubAfter(Output) : To.FlowInPoint;

        private void OnEndMoved(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName is not (nameof(NodeVm.FlowInPoint) or nameof(NodeVm.FlowOutPoint)
                or nameof(NodeVm.IsOutside))) return;
            OnPropertyChanged(nameof(Start));
            OnPropertyChanged(nameof(End));
        }

        private bool _isDropTarget;   // a dragged node is over this wire
        public bool IsDropTarget { get => _isDropTarget; set => SetProperty(ref _isDropTarget, value); }
        private bool _isSkipped;   // the debugger took the other path
        public bool IsSkipped { get => _isSkipped; set => SetProperty(ref _isSkipped, value); }
        private bool _isTaken;
        public bool IsTaken { get => _isTaken; set => SetProperty(ref _isTaken, value); }
    }
}