namespace Subassembly_Editor.Options
{
    /// <summary>Everything about how the preview looks. The values here are the defaults.
    /// It never changes: a new setting makes a new copy, so the preview knows it must redraw.</summary>
    public sealed record PreviewLook
    {
        public double MinorSpacing { get; init; } = 1;        // drawing units
        public double MajorSpacing { get; init; } = 5;

        public string BackgroundColor { get; init; } = "#14171D";
        public string MinorColor { get; init; } = "#1E222B";
        public string MajorColor { get; init; } = "#323948";
        public string XAxisColor { get; init; } = "#E5484D";  // red
        public string YAxisColor { get; init; } = "#46A758";  // green

        public string LinkColor { get; init; } = "#2DD4A7";
        public double LinkWidth { get; init; } = 2.5;
        public string PointColor { get; init; } = "#FFFFFF";
        public double PointSize { get; init; } = 4.5;         // radius in pixels

        public double NameSize { get; init; } = 12;           // point names
        public double CodeSize { get; init; } = 11;           // link codes
        public string CodeColor { get; init; } = "#6B7385";
    }
}