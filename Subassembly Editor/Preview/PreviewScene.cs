namespace Subassembly_Editor.Preview
{
    public sealed record PreviewPoint(string Name, double X, double Y, bool IsBuilt = true, bool IsNew = false)
    {
        public bool IsAuxiliary { get; init; }  // has its own look
        public string Code { get; init; } = "";   // point codes, such as "Crown,Top"
    }

    public sealed record PreviewLink(PreviewPoint Start, PreviewPoint End, string Code, bool IsBuilt = true)
    {
        public string Name { get; init; } = "";
        public string Label { get; init; } = "";  // the name to write, on one piece of the link only
        public bool IsChosen { get; init; }     // part of the shape that is picking
        public bool IsAuxiliary { get; init; }  // drawn dashed
    }

    /// <summary>An area to hatch: one or more closed loops.</summary>
    public sealed record PreviewShape(string Code, IReadOnlyList<IReadOnlyList<PreviewPoint>> Loops, bool IsBuilt = true)
    {
        public string Name { get; init; } = "";   // such as "S1"
    }

    /// <summary>What a click in the preview does for a shape.</summary>
    public enum PickMode { None, Area, Links }

    /// <summary>A click while picking: the place, and the link under the mouse ("" = none).</summary>
    public sealed record PreviewPick(double X, double Y, string Link);


    /// <summary>One point of a surface profile.</summary>
    public sealed record PreviewVertex(Guid Id, double X, double Y);

    /// <summary>A target surface: flat at height Y, or a profile when it has 2 points or more.</summary>
    public sealed record PreviewSurface(string Name, double Y)
    {
        public string Target { get; init; } = "";   // the target that moves with this line
        public IReadOnlyList<PreviewVertex> Vertices { get; init; } = [];
    }

    /// <summary>A surface point is added, moved or removed in the preview.</summary>
    public sealed record SurfaceEdit(string Target, Guid Id, double X = 0, double Y = 0);

    /// <summary>A dashed line across the preview: the baseline or a target.</summary>
    public sealed record PreviewGuide(string Label, double Position, bool IsVertical, string Color)
    {
        public string Target { get; init; } = "";   // empty = cannot be dragged (baseline)
    }

    /// <summary>A line is being dragged to a new place in the preview.</summary>
    public sealed record TargetDrag(string Target, double Position);

    /// <summary>Everything the preview draws. A new scene replaces the old one.</summary>
    public sealed record PreviewScene(IReadOnlyList<PreviewPoint> Points, IReadOnlyList<PreviewLink> Links)
    {
        public static PreviewScene Empty { get; } = new([], []);

        public IReadOnlyList<PreviewGuide> Guides { get; init; } = [];

        public IReadOnlyList<PreviewSurface> Surfaces { get; init; } = [];

        public IReadOnlyList<PreviewShape> Shapes { get; init; } = [];

        public PickMode Pick { get; init; }

        // shown only in the Visual Studio designer
        public static PreviewScene Sample { get; } = MakeSample();

        private static PreviewScene MakeSample()
        {
            var origin = new PreviewPoint("Origin", 0, 0);
            var p1 = new PreviewPoint("P1", 3.6, -0.072, IsNew: true);
            var p2 = new PreviewPoint("P2", 5.6, -0.172, IsBuilt: false);
            return new([origin, p1, p2], [new(origin, p1, "Top") { Label = "L1" }, new(p1, p2, "Top", IsBuilt: false) { Label = "L2" }])
            {
                Guides = [new("Target (4.5)", 4.5, true, "#E0B040")],
                Shapes = [new("Pave", [[origin, p1, p2]])]
            };
        }
    }
}