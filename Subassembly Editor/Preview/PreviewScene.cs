namespace Subassembly_Editor.Preview
{
    public sealed record PreviewPoint(string Name, double X, double Y, bool IsBuilt = true, bool IsNew = false);

    public sealed record PreviewLink(PreviewPoint Start, PreviewPoint End, string Code, bool IsBuilt = true);

    /// <summary>A target surface. For now it is flat, at height Y.</summary>
    public sealed record PreviewSurface(string Name, double Y)
    {
        public string Target { get; init; } = "";   // the target that moves with this line
    }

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

        // shown only in the Visual Studio designer
        public static PreviewScene Sample { get; } = MakeSample();

        private static PreviewScene MakeSample()
        {
            var origin = new PreviewPoint("Origin", 0, 0);
            var p1 = new PreviewPoint("P1", 3.6, -0.072, IsNew: true);
            var p2 = new PreviewPoint("P2", 5.6, -0.172, IsBuilt: false);
            return new([origin, p1, p2], [new(origin, p1, "Top"), new(p1, p2, "Top", IsBuilt: false)])
            {
                Guides = [new("Target (4.5)", 4.5, true, "#E0B040")]
            };
        }
    }
}