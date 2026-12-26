using WPFLib.Common;

namespace Subassembly_Editor.Nodes.Vm
{
    public class DataLinkVm(PinVm from, PinVm to) : ViewModelBase
    {
        private bool _isValid = true;

        public PinVm From { get; } = from;
        public PinVm To { get; } = to;
        public bool IsValid { get => _isValid; set => SetProperty(ref _isValid, value); }
    }
}