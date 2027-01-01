using WPFLib.Common;

namespace NodeGraph.Nodes
{
    /// <summary>One named flow output of a node that has several, such as True and False.</summary>
    public class FlowOutputVm(NodeVm node, int index) : ViewModelBase
    {
        private bool _isConnected;

        public NodeVm Node { get; } = node;
        public int Index { get; } = index;
        public string Name => Node.OutputName(Index);
        public string Color => Node.OutputColor(Index);
        public void Refresh() => OnPropertyChanged(nameof(Name));
        public bool IsConnected { get => _isConnected; set => SetProperty(ref _isConnected, value); }
    }
}