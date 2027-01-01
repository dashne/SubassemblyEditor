using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    public class BaselineNodeVm : SourceNodeVm
    {
        public BaselineNodeVm() : base("Baseline", Core.BaselineNode.Properties, "Station") { }
    }
}