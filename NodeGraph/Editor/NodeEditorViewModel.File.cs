using NodeGraph.Nodes;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace NodeGraph.Editor
{
    public abstract partial class NodeEditorViewModel
    {
        private sealed record NodeData(string Type, Dictionary<string, JsonElement> Values);
        // Output is written only from the third output on, so other files stay as they were
        private sealed record FlowData(int From, int To, bool IsNo,
            [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Output = 0);
        private sealed record WireData(int From, string FromPin, int To, string ToPin);
        // Parent: the place of the outer group in the list, which is always before this one
        private sealed record GroupData(string Title, List<int> Nodes, int? Parent = null,
                                        double? X = null, double? Y = null);

        // the nodes and wires; a derived class adds its own entries to the same file
        private sealed record GraphData(int Version, List<NodeData> Nodes,
                                        List<FlowData>? Flow, List<WireData>? Wires,
                                        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
                                        List<GroupData>? Groups = null);

        private string _savedText = "";   // the graph as it was last saved

        public string? FilePath { get; private set; }
        public bool IsModified => Serialize() != _savedText;

        public void New()
        {
            Clear();
            ForgetEdits();   // another graph: nothing to undo
            FilePath = null;
            _savedText = Serialize();
        }

        /// <summary>Removes everything that a file holds.</summary>
        protected virtual void Clear()
        {
            CurrentGroup = null;
            _views.Clear();
            LoadGroups([]);
            Links.Clear();
            DataLinks.Clear();
            Nodes.Clear();
        }

        public void Save(string path)
        {
            var text = Serialize();
            File.WriteAllText(path, text);
            FilePath = path;
            _savedText = text;
        }

        public void Load(string path)
        {
            var text = File.ReadAllText(path);
            var graph = JsonSerializer.Deserialize<GraphData>(text)
                        ?? throw new InvalidDataException("The file is empty.");

            // build everything FIRST: if the file is bad, your graph stays as it is
            var nodes = graph.Nodes.Select(CreateNode).ToList();
            var flow = (graph.Flow ?? [])
                .Select(f => new LinkVm(nodes[f.From], nodes[f.To], f.Output > 0 ? f.Output : f.IsNo ? 1 : 0)).ToList();
            var wires = (graph.Wires ?? [])
                .Select(w => (new DataLinkVm(nodes[w.From].Pin(w.FromPin), nodes[w.To].Pin(w.ToPin)), int.MaxValue))
                .ToList();
            var groups = new List<GroupState>();
            foreach (var g in graph.Groups ?? [])
            {
                var inside = g.Nodes.Select(i => nodes[i]).ToList();

                // a box without a saved place goes where its nodes are
                var place = g is { X: { } x, Y: { } y } ? new System.Windows.Point(x, y)
                    : inside.Count == 0 ? default
                    : new(inside.Min(n => n.Location.X), inside.Min(n => n.Location.Y));

                groups.Add(new GroupState(new GroupVm(this, g.Title, place), inside,
                                          g.Parent is { } p ? groups[p].Group : null));
            }
            var loadExtra = ReadExtra(text);   // checks now, before the old graph is removed

            New();
            loadExtra(() => Restore(nodes, flow, wires));
            LoadGroups(groups);
            ForgetEdits();   // loading is not something to undo
            FilePath = path;
            _savedText = Serialize();
        }

        /// <summary>Adds more entries to the file.</summary>
        protected virtual void SaveExtra(JsonObject file) { }

        /// <summary>
        /// Reads those entries and throws if they are bad. The returned action puts them into the editor;
        /// it must call "restore" once, which adds the nodes and wires.
        /// </summary>
        protected virtual Action<Action> ReadExtra(string text) => restore => restore();

        private string Serialize()
        {
            var nodes = Nodes.Select(node => new NodeData(
                node.GetType().Name,
                node.SavedProperties().ToDictionary(
                    p => p.Name,
                    p => JsonSerializer.SerializeToElement(p.GetValue(node), p.PropertyType)))).ToList();

            // a wire stores the NUMBER of each node in the list
            var flow = Links.Select(l => new FlowData(
                Nodes.IndexOf(l.From), Nodes.IndexOf(l.To), l.IsNo, l.Output > 1 ? l.Output : 0)).ToList();
            var wires = DataLinks.Select(w => new WireData(
                Nodes.IndexOf(w.From.Node), w.From.Node.PinName(w.From),
                Nodes.IndexOf(w.To.Node), w.To.Node.PinName(w.To))).ToList();

            var groups = Groups.Select(g => new GroupData(   // outer ones are first
                g.Title, g.Live.Select(n => Nodes.IndexOf(n)).ToList(),
                g.Parent == null ? null : Groups.IndexOf(g.Parent), g.Location.X, g.Location.Y)).ToList();

            var file = (JsonObject)JsonSerializer.SerializeToNode(
                new GraphData(2, nodes, flow, wires, groups.Count > 0 ? groups : null))!;
            SaveExtra(file);
            return file.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
        }

        // the saved name is the class name; only the types of this editor can be loaded
        private NodeVm CreateNode(NodeData data)
        {
            var node = Kinds.Select(kind => kind.Create()).FirstOrDefault(n => n.GetType().Name == data.Type)
                       ?? throw new InvalidDataException($"Unknown node type: {data.Type}");

            foreach (var p in node.SavedProperties())
                if (data.Values.TryGetValue(p.Name, out var value))
                    p.SetValue(node, value.Deserialize(p.PropertyType));
            return node;
        }
    }
}