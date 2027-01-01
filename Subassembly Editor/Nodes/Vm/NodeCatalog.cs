using Subassembly_Editor.Nodes.View;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>All node types. A new node gets ONE entry here: name, color, view, name start,
    /// menu category and icon.</summary>
    public static class NodeCatalog
    {
        public static IReadOnlyList<NodeKind> All { get; } =
        [
            // Geometry
            new("Point", "#2DD4A7", () => new PointNodeVm(), typeof(PointNodeView), "Point P", "Geometry",
                "M2.5,8 a5.5,5.5 0 1 0 11.0,0 a5.5,5.5 0 1 0 -11.0,0 M7,8 a1,1 0 1 0 2,0 a1,1 0 1 0 -2,0"),
            new("Link", "#4FC3F7", () => new LinkNodeVm(), typeof(LinkNodeView), "Link L", "Geometry",
                "M4.5,11.5 L11.5,4.5 M1,13 a2,2 0 1 0 4,0 a2,2 0 1 0 -4,0 M11,3 a2,2 0 1 0 4,0 a2,2 0 1 0 -4,0"),

            new("Shape", "#9CCC65", () => new ShapeNodeVm(), typeof(ShapeNodeView), "Shape S", "Geometry",
                "M8,2 L14,6.5 L12,13.5 L3,14 L2,6 Z"),

            // Auxiliary
            new("Aux Point", "#2DD4A7", () => new PointNodeVm { IsAuxiliary = true, Title = "AuxPoint AP1" }, typeof(PointNodeView), "AuxPoint AP", "Auxiliary",
                "M13.4,9 A5.5,5.5 0 0 1 9,13.4 M7,13.4 A5.5,5.5 0 0 1 2.6,9 M2.6,7 A5.5,5.5 0 0 1 7,2.6 M9,2.6 A5.5,5.5 0 0 1 13.4,7 M7,8 a1,1 0 1 0 2,0 a1,1 0 1 0 -2,0"),
            new("Aux Link", "#4FC3F7", () => new LinkNodeVm { IsAuxiliary = true, Title = "AuxLink AL1" }, typeof(LinkNodeView), "AuxLink AL", "Auxiliary",
                "M4.5,11.5 L6,10 M7.2,8.8 L8.8,7.2 M10,6 L11.5,4.5 M1,13 a2,2 0 1 0 4,0 a2,2 0 1 0 -4,0 M11,3 a2,2 0 1 0 4,0 a2,2 0 1 0 -4,0"),
            new("Aux Curve", "#7E8CFF", () => new CurveNodeVm { IsAuxiliary = true, Title = "AuxCurve AL1" }, typeof(CurveNodeView), "AuxCurve AL", "Auxiliary",
                "M2,13 Q3.2,10 4.6,8.4 M6,7 Q8,5.4 10,7 M11.4,8.4 Q12.8,10 14,13 M1,13 a1.5,1.5 0 1 0 3,0 a1.5,1.5 0 1 0 -3,0 M12,13 a1.5,1.5 0 1 0 3,0 a1.5,1.5 0 1 0 -3,0"),
            new("Aux Surface Link", "#26C6DA", () => new SurfaceLinkNodeVm { IsAuxiliary = true, Title = "AuxSurface Link AL1" }, typeof(SurfaceLinkNodeView), "AuxSurface Link AL", "Auxiliary",
                "M1.5,11 L3,9.1 M4.2,7.6 L5.5,6 L6.5,6.8 M8.2,8.1 L10,9.5 L11,8.3 M12.6,6.3 L14.5,4 M3,15 L4.5,13 M7,15 L8.5,13 M11,15 L12.5,13"),
            new("Aux Mark Point", "#FFB74D", () => new MarkPointNodeVm { IsAuxiliary = true, Title = "AuxMark Point AP1" }, typeof(MarkPointNodeView), "AuxMark Point AP", "Auxiliary",
                "M8,14.5 L4,8 A4.6,4.6 0 1 1 12,8 Z M7,5.8 a1,1 0 1 0 2,0 a1,1 0 1 0 -2,0"),
            new("Aux Intersection", "#2DD4A7", () => new IntersectionNodeVm { IsAuxiliary = true, Title = "AuxIntersection AP1" }, typeof(IntersectionNodeView), "AuxIntersection AP", "Auxiliary",
                "M2,3 L3.2,4.2 M4.6,5.6 L5.8,6.8 M10.2,9.2 L11.4,10.4 M12.8,11.8 L14,13 M2,13 L3.2,11.8 M4.6,10.4 L5.8,9.2 M10.2,6.8 L11.4,5.6 M12.8,4.2 L14,3 M5.5,8 a2.5,2.5 0 1 0 5.0,0 a2.5,2.5 0 1 0 -5.0,0"),

            // Advanced Geometry
            new("Intersection Point", "#2DD4A7", () => new IntersectionNodeVm(), typeof(IntersectionNodeView), "Intersection Point P", "Advanced Geometry",
                "M2,3 L5.8,6.8 M10.2,9.2 L14,13 M2,13 L5.8,9.2 M10.2,6.8 L14,3 M5.5,8 a2.5,2.5 0 1 0 5.0,0 a2.5,2.5 0 1 0 -5.0,0"),
            new("Surface Link", "#26C6DA", () => new SurfaceLinkNodeVm(), typeof(SurfaceLinkNodeView), "Surface Link L", "Advanced Geometry",
                "M1.5,11 L5.5,6 L10,9.5 L14.5,4 M3,15 L4.5,13 M7,15 L8.5,13 M11,15 L12.5,13"),
            new("Curve", "#7E8CFF", () => new CurveNodeVm(), typeof(CurveNodeView), "Curve L", "Advanced Geometry",
                "M2,13 Q8,-2 14,13 M1,13 a1.5,1.5 0 1 0 3,0 a1.5,1.5 0 1 0 -3,0 M12,13 a1.5,1.5 0 1 0 3,0 a1.5,1.5 0 1 0 -3,0"),
            new("Fillet Arc", "#F06292", () => new FilletArcNodeVm(), typeof(FilletArcNodeView), "Fillet Arc L", "Advanced Geometry",
                "M2,2 L2,8 Q2,14 8,14 L14,14"),
            new("Daylight Rounding", "#AED581", () => new DaylightRoundingNodeVm(), typeof(DaylightRoundingNodeView), "Daylight Rounding L", "Advanced Geometry",
                "M2,4 L7,9 Q9,11 12,11 L14.5,11 M2,11 L5,11"),
            new("Offset Geometry", "#4DB6AC", () => new OffsetNodeVm(), typeof(OffsetNodeView), "Offset L", "Advanced Geometry",
                "M2,12 L7,5 L14,9 M4,15 L8,9.5 L14,13"),
            new("Loop Geometry", "#BA68C8", () => new LoopNodeVm(), typeof(LoopNodeView), "Loop LO", "Advanced Geometry",
                "M13,8 a5,5 0 1 1 -1.5,-3.5 M11.5,1.5 L11.5,4.5 L8.5,4.5"),
            new("Get Mark Point", "#FFB74D", () => new MarkPointNodeVm(), typeof(MarkPointNodeView), "Mark Point P", "Advanced Geometry",
                "M8,14.5 L4,8 A4.6,4.6 0 1 1 12,8 Z M7,5.8 a1,1 0 1 0 2,0 a1,1 0 1 0 -2,0"),

            // General
            new("Number", "#FFA53D", () => new NumberNodeVm(), typeof(NumberNodeView), "Number N",
                Icon: "M6,2 L4.5,14 M11.5,2 L10,14 M2.5,5.5 L14,5.5 M2,10.5 L13.5,10.5"),
            new("Text", "#5CB8FF", () => new TextNodeVm(), typeof(TextNodeView), "Text T",
                Icon: "M3,3.5 L13,3.5 M8,3.5 L8,13.5 M6,13.5 L10,13.5"),
            new("Property", "#B98CFF", () => new PropertyNodeVm(), typeof(PropertyNodeView),
                Icon: "M2.5,2.5 L13.5,2.5 L13.5,13.5 L2.5,13.5 Z M5,6 L11,6 M5,10 L9,10"),
            new("Method", "#FF7AA2", () => new MethodNodeVm(), typeof(MethodNodeView),
                Icon: "M5,2.5 Q1,8 5,13.5 M11,2.5 Q15,8 11,13.5 M6.5,6.5 L9.5,9.5 M9.5,6.5 L6.5,9.5"),
            new("Math", "#F2C94C", () => new MathNodeVm(), typeof(MathNodeView),
                Icon: "M1.5,5 L7.5,5 M4.5,2 L4.5,8 M9,10.5 L14.5,10.5 M9,13.5 L14.5,13.5"),
            new("Trigonometry", "#4DD0E1", () => new TrigNodeVm(), typeof(TrigNodeView),
                Icon: "M1,8 Q4.5,0 8,8 T15,8"),
            new("Variable", "#E57373", () => new VariableNodeVm(), typeof(VariableNodeView), "Variable V",
                Icon: "M3,3 L13,13 M13,3 L3,13"),
            new("Logic", "#F2994A", () => new LogicNodeVm(), typeof(LogicNodeView),
                Icon: "M3,3 L8,3 Q13,3 13,8 Q13,13 8,13 L3,13 Z M1,6 L3,6 M1,10 L3,10 M13,8 L15,8"),
            new("Set Output", "#F2C94C", () => new OutputNodeVm(), typeof(OutputNodeView), "Set Output O",
                Icon: "M2,8 L10,8 M7,5 L10,8 L7,11 M12,3 L14,3 L14,13 L12,13"),
            new("Layout Mode", "#F78C6C", () => new LayoutModeNodeVm(), typeof(LayoutModeNodeView), "Layout Mode LM",
                Icon: "M2,2 L14,2 L14,14 L2,14 Z M2,6 L14,6 M6,6 L6,14"),
            new("Baseline", "#56CCF2", () => new BaselineNodeVm(), typeof(BaselineNodeView),
                Icon: "M1,8 L4,8 M6,8 L10,8 M12,8 L15,8 M8,3 L8,5 M8,11 L8,13"),
            new("SE", "#BB6BD9", () => new SENodeVm(), typeof(SENodeView),
                Icon: "M2,12 L14,4 M2,12 L14,12"),
            new("Cant", "#6FCF97", () => new CantNodeVm(), typeof(CantNodeView),
                Icon: "M2,11 L14,6 M4,10 L4,13 M12,7 L12,13 M2,13 L14,13"),
            new("Set Mark Point", "#FFB74D", () => new SetMarkPointNodeVm(), typeof(SetMarkPointNodeView), "Set Mark Point SM",
                Icon: "M8,14.5 L4,8 A4.6,4.6 0 1 1 12,8 Z M6,6 L7.5,7.5 L10,4.5"),
            new("Switch", "#F78C6C", () => new SwitchNodeVm(), typeof(SwitchNodeView), "Switch SW",
                Icon: "M1,8 L6,8 L11,2.5 L15,2.5 M6,8 L15,8 M6,8 L11,13.5 L15,13.5"),
            new("Report Message", "#FF6B6B", () => new ReportMessageNodeVm(), typeof(ReportMessageNodeView), "Report Message RM",
                Icon: "M2,3 L14,3 L14,11 L8,11 L5,14 L5,11 L2,11 Z M8,5 L8,7.5 M8,9 L8,9.2"),
            new("Decision", "#F78C6C", () => new DecisionNodeVm(), typeof(DecisionNodeView), "Decision D",
                Icon: "M2,8 L7,8 L13,3 M7,8 L13,13 M9.5,3 L13,3 L13,6.3 M9.5,13 L13,13 L13,9.7"),
        ];
    }
}