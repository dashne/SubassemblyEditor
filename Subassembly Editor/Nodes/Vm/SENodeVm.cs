using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    public class SENodeVm : SourceNodeVm
    {
        public SENodeVm() : base("SE", [.. Core.SENode.OutputProperties.Select(p => p.Name)], "LeftLI") { }
    }
}