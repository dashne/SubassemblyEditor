using WPFLib.Common;

namespace NodeGraph.Nodes
{
    public class DataLinkVm(PinVm from, PinVm to) : ViewModelBase
    {
        private bool _isValid = true;

        public PinVm From { get; } = from;
        public PinVm To { get; } = to;
        public bool IsValid { get => _isValid; set => SetProperty(ref _isValid, value); }

        private bool _isHighlighted, _isDimmed;
        public bool IsHighlighted { get => _isHighlighted; set => SetProperty(ref _isHighlighted, value); }
        public bool IsDimmed { get => _isDimmed; set => SetProperty(ref _isDimmed, value); }

        /// <summary>Not drawn: both ends are in one box, or both are outside the open group.</summary>
        public bool IsInFold => (From.Node.IsOutside && To.Node.IsOutside)
                                || (From.Node.FoldedIn != null && From.Node.FoldedIn == To.Node.FoldedIn);
        public void RefreshFold() => OnPropertyChanged(nameof(IsInFold));

        // the ends as they are drawn
        public System.Windows.Point Start => From.Node.IsOutside ? To.Stub : From.Anchor;
        public System.Windows.Point End => To.Node.IsOutside ? From.Stub : To.Anchor;

        private bool _isDropTarget;   // a dragged node is over this wire
        public bool IsDropTarget { get => _isDropTarget; set => SetProperty(ref _isDropTarget, value); }

        private string _value = "";   // the number on the wire while debugging
        public string Value { get => _value; set => SetProperty(ref _value, value); }

        private bool _isTaken;   // the debugger passed data through this wire
        public bool IsTaken { get => _isTaken; set => SetProperty(ref _isTaken, value); }
    }
}