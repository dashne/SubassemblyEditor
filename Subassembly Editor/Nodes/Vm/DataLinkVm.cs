namespace Subassembly_Editor.Nodes.Vm
{
    public class DataLinkVm(PinVm from, PinVm to)
    {
        public PinVm From { get; } = from;
        public PinVm To { get; } = to;
    }
}