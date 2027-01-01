namespace Subassembly_Editor.Options
{
    /// <summary>Everything about how the preview looks. The values here are the defaults.
    /// It never changes: a new setting makes a new copy, so the preview knows it must redraw.</summary>
    public sealed record PreviewLook
    {
        public bool ShowGrid { get; init; } = true;          // the axes stay when it is off
        public bool ShowPointNames { get; init; } = true;
        public bool ShowPointCodes { get; init; } = true;
        public bool ShowLinkNames { get; init; } = true;
        public bool ShowLinkCodes { get; init; } = true;
        public bool ShowShapeNames { get; init; } = true;
        public bool ShowShapeCodes { get; init; } = true;
        public double MinorSpacing { get; init; } = 1;        // drawing units
        public double MajorSpacing { get; init; } = 5;

        public string BackgroundColor { get; init; } = "#14171D";
        public string MinorColor { get; init; } = "#1E222B";
        public string MajorColor { get; init; } = "#323948";
        public string XAxisColor { get; init; } = "#E5484D";  // red
        public string YAxisColor { get; init; } = "#46A758";  // green

        public string LinkColor { get; init; } = "#2DD4A7";
        public double LinkWidth { get; init; } = 2.5;

        // shape fill: one colour for each code; "" is the colour of a shape with no code
        public IReadOnlyDictionary<string, string> HatchColorByCode { get; init; } =
            new Dictionary<string, string> { [""] = "#9CCC65" };
        public double HatchOpacity { get; init; } = 0.35;      // 0 = invisible, 1 = solid

        public string PointColor { get; init; } = "#FFFFFF";
        public double PointSize { get; init; } = 4.5;         // radius in pixels

        // auxiliary points (AP) and links (AL) have their own look
        public string AuxLinkColor { get; init; } = "#2DD4A7";
        public double AuxLinkWidth { get; init; } = 2;
        public string AuxPointColor { get; init; } = "#FFFFFF";
        public double AuxPointSize { get; init; } = 4.5;

        public double NameSize { get; init; } = 12;           // point names
        public double CodeSize { get; init; } = 11;           // link codes
        public string CodeColor { get; init; } = "#6B7385";

        // a code that is not in the list gets one of these, always the same one for the same code
        private static readonly string[] Palette =
            ["#4FA3FF", "#FFA94D", "#B197FC", "#FF6B81", "#3BC9DB", "#FFD43B", "#F783AC", "#63E6BE"];

        // "Pave,Top" -> Pave, Top
        public static string[] Codes(string text) =>
            text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        // the colour of a shape: its first code that is in the list, else an automatic colour
        public string HatchColor(string codes)
        {
            var list = Codes(codes);
            if (list.Length == 0) return Stored("") ?? "#9CCC65";

            foreach (var code in list)
                if (Stored(code) is { } color) return color;

            uint hash = 0;
            foreach (char letter in list[0].ToUpperInvariant()) hash = unchecked(hash * 31 + letter);
            return Palette[hash % (uint)Palette.Length];
        }

        private string? Stored(string code) => HatchColorByCode
            .FirstOrDefault(x => x.Key.Equals(code, StringComparison.OrdinalIgnoreCase)).Value;
    }
}