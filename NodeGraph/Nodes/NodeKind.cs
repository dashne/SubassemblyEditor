namespace NodeGraph.Nodes
{
    /// <summary>One node type: menu name, menu color, how to make it, its view and how to number it.</summary>
    public sealed record NodeKind(string Name, string Color, Func<NodeVm> Create,
        Type? View = null,
        string Prefix = "", bool NewGroup = false)
    {
        // shown in the Visual Studio designer only
        public static IReadOnlyList<NodeKind> Sample { get; } =
        [
            new("First node", "#2DD4A7", () => new NodeVm()),
            new("Second node", "#4FC3F7", () => new NodeVm()),
            new("Third node", "#B98CFF", () => new NodeVm(), NewGroup: true),
        ];
    }
}
