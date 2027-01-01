namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>The pin types that only subassemblies have.</summary>
    public static class PinTypes
    {
        private const string Color = "#B98CFF";

        public static PinType NumberOrBool { get; } = new("#6EE787", alsoTakes: [PinType.Number, PinType.Boolean]);
        public static PinType Point { get; } = new(Color);
        public static PinType Message { get; } = new("#5CB8FF", alsoTakes: [PinType.Text, PinType.Number, PinType.Boolean]);
        public static PinType Link { get; } = new(Color);
        public static PinType Links { get; } = new(Color);   // a whole list, from a loop
        public static PinType Element { get; } = new(Color, alsoTakes: [Point, Link]);
        public static PinType PointOrText { get; } = new(Color, alsoTakes: [Point, PinType.Text]);
    }
}