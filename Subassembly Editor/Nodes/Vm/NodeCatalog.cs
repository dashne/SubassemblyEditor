namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>One node type: menu name, menu color, how to make it and how to number it.</summary>
    public sealed record NodeKind(string Name, string Color, Func<NodeVm> Create,
        string Prefix = "", bool NewGroup = false);

    /// <summary>All node types. A new node gets ONE line here.</summary>
    public static class NodeCatalog
    {
        public static IReadOnlyList<NodeKind> All { get; } =
        [
            new("Point",    "#2DD4A7", () => new PointNodeVm(),    "Point P"),
            new("Link",     "#4FC3F7", () => new LinkNodeVm(),     "Link L"),
            new("Shape",    "#9CCC65", () => new ShapeNodeVm(),    "Shape S"),
            new("Number",   "#FFA53D", () => new NumberNodeVm(),   "Number N"),
            new("Text",     "#5CB8FF", () => new TextNodeVm(),     "Text T"),
            new("Property", "#B98CFF", () => new PropertyNodeVm(), NewGroup: true),
            new("Method",   "#FF7AA2", () => new MethodNodeVm()),
            new("Math",     "#F2C94C", () => new MathNodeVm()),
            new("Decision", "#F78C6C", () => new DecisionNodeVm(), "Decision D"),
        ];
    }
}