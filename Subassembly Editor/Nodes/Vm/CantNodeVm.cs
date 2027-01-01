using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    public class CantNodeVm : SourceNodeVm
    {
        public CantNodeVm() : base("Cant", [.. Core.CantNode.OutputProperties.Select(p => p.Name)], "PivotType") { }
    }
}