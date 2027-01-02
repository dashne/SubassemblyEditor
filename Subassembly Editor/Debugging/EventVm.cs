using NodeGraph.Nodes;

namespace Subassembly_Editor.Debugging
{
    /// <summary>One line of the Event Viewer. IsNew marks the message of the current debug step.</summary>
    public sealed record EventVm(NodeVm? Node, string Level, string Source, string Text, bool IsNew = false)
    {
        // shown in the Visual Studio designer only
        public static IReadOnlyList<EventVm> Samples { get; } =
        [
            new(null, "Informational", "Report Message RM1", "info"),
            new(null, "Warning", "Report Message RM2", "X = 3.5", IsNew: true),
            new(null, "Error", "Report Message RM3", "The surface is missing")
        ];
    }
}