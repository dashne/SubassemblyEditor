namespace Subassembly_Editor.Debugging
{
    /// <summary>One row of the values panel.</summary>
    public sealed record DebugValue(string Name, string Value, bool IsNew = false)
    {
        // shown only in the Visual Studio designer
        public static IReadOnlyList<DebugValue> Samples { get; } =
        [
            new("Origin", "X 0.000   Y 0.000"),
            new("P1", "X 3.000   Y 0.000"),
            new("P2", "X 6.000   Y -0.060", true)
        ];
    }
}