using System.Windows.Input;

namespace NodeGraph.Nodes
{
    /// <summary>One node type: menu name, color, how to make it, its view, how to number it,
    /// its menu category and its icon (lines in a 16x16 box, path syntax).
    /// A category may have sub categories: "Geometry/Curves".</summary>
    public sealed record NodeKind(string Name, string Color, Func<NodeVm> Create,
        Type? View = null,
        string Prefix = "", string Category = "General", string Icon = "")
    {
        // shown in the Visual Studio designer only
        public static IReadOnlyList<NodeKind> Sample { get; } =
        [
            new("First node", "#2DD4A7", () => new NodeVm(), Category: "Geometry", Icon: "M3,8 L13,8 M8,3 L8,13"),
            new("Second node", "#4FC3F7", () => new NodeVm(), Category: "Geometry/Sub category", Icon: "M3,13 L13,3"),
            new("Third node", "#B98CFF", () => new NodeVm(), Icon: "M3,3 L13,3 L13,13 L3,13 Z"),
        ];
    }

    /// <summary>One row of the add-node menu: a command, or a category with its rows.</summary>
    public sealed record MenuEntry(string Name, string Icon = "", string Color = "Transparent",
        ICommand? Command = null, object? Parameter = null, IReadOnlyList<MenuEntry>? Children = null,
        bool IsEnabled = true, bool LineAfter = false)
    {
        // the node types as a tree, built from the category paths, in the order they are listed
        public static IReadOnlyList<MenuEntry> Of(IEnumerable<NodeKind> kinds, ICommand? add, int depth = 0) =>
        [..
            kinds.GroupBy(kind =>
                {
                    var path = kind.Category.Split('/', StringSplitOptions.RemoveEmptyEntries);
                    return depth < path.Length ? path[depth] : (object)kind;   // a kind stays at its own level
                })
                .Select(group => group.Key is NodeKind kind
                    ? new MenuEntry(kind.Name, kind.Icon, kind.Color, add, kind.Name)
                    : new MenuEntry((string)group.Key, Children: Of(group, add, depth + 1)))
        ];

        // shown in the Visual Studio designer only
        public static IReadOnlyList<MenuEntry> Sample { get; } = Of(NodeKind.Sample, null);
    }
}