using Subassembly_Editor.Nodes.View;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>All node types. A new node gets ONE line here.</summary>
    public static class NodeCatalog
    {
        public static IReadOnlyList<NodeKind> All { get; } =
        [
            new("Point",    "#2DD4A7", () => new PointNodeVm(), typeof(PointNodeView),    "Point P"),
            new("Link",     "#4FC3F7", () => new LinkNodeVm(), typeof(LinkNodeView),     "Link L"),
            new("Aux Point", "#2DD4A7", () => new PointNodeVm { IsAuxiliary = true, Title = "AuxPoint AP1" }, typeof(PointNodeView), "AuxPoint AP"),
            new("Aux Link",  "#4FC3F7", () => new LinkNodeVm { IsAuxiliary = true, Title = "AuxLink AL1" },   typeof(LinkNodeView),  "AuxLink AL"),
            new("Surface Link", "#26C6DA", () => new SurfaceLinkNodeVm(), typeof(SurfaceLinkNodeView), "Surface Link L"),
            new("Aux Surface Link", "#26C6DA", () => new SurfaceLinkNodeVm { IsAuxiliary = true, Title = "AuxSurface Link AL1" }, typeof(SurfaceLinkNodeView), "AuxSurface Link AL"),
            new("Intersection", "#2DD4A7", () => new IntersectionNodeVm(), typeof(IntersectionNodeView), "Intersection P"),
            new("Aux Intersection", "#2DD4A7", () => new IntersectionNodeVm { IsAuxiliary = true, Title = "AuxIntersection AP1" }, typeof(IntersectionNodeView), "AuxIntersection AP"),
            new("Shape",    "#9CCC65", () => new ShapeNodeVm(), typeof(ShapeNodeView),    "Shape S"),
            new("Number",   "#FFA53D", () => new NumberNodeVm(), typeof(NumberNodeView),   "Number N"),
            new("Text",     "#5CB8FF", () => new TextNodeVm(), typeof(TextNodeView),     "Text T"),
            new("Property", "#B98CFF", () => new PropertyNodeVm(), typeof(PropertyNodeView), NewGroup: true),
            new("Method",   "#FF7AA2", () => new MethodNodeVm(), typeof(MethodNodeView)),
            new("Math",     "#F2C94C", () => new MathNodeVm(), typeof(MathNodeView)),
            new("Decision", "#F78C6C", () => new DecisionNodeVm(), typeof(DecisionNodeView), "Decision D"),
        ];
    }
}