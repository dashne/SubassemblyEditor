using Subassembly_Editor.Nodes.Vm;

namespace Subassembly_Editor.Vm
{
    /// <summary>One line of the problems list. Node is null when no single node is to blame.</summary>
    public sealed record ProblemVm(NodeVm? Node, string Message, bool IsError = true)
    {
        // shown in the Visual Studio designer only
        public static IReadOnlyList<ProblemVm> Sample { get; } =
        [
            new(null, "Point P3: Not before this node: P5"),
            new(null, "Link L4: Choose two different points"),
            new(null, "Point P6 is not connected to the flow", IsError: false)
        ];
    }
}