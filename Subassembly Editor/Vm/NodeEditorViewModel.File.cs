using Subassembly_Editor.Nodes.Vm;
using System.IO;
using System.Text.Json;

namespace Subassembly_Editor.Vm
{
    public partial class NodeEditorViewModel
    {
        private sealed record NodeData(string Type, Dictionary<string, JsonElement> Values);
        private sealed record GraphData(int Version, List<NodeData> Nodes);

        public string? FilePath { get; private set; }   // the file we are working on

        public void Save(string path)
        {
            var nodes = Nodes.Select(node => new NodeData(
                node.GetType().Name,
                node.SavedProperties().ToDictionary(
                    p => p.Name,
                    p => JsonSerializer.SerializeToElement(p.GetValue(node), p.PropertyType)))).ToList();

            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(path, JsonSerializer.Serialize(new GraphData(1, nodes), options));
            FilePath = path;
        }
        public void Load(string path)
        {
            var graph = JsonSerializer.Deserialize<GraphData>(File.ReadAllText(path))
                        ?? throw new InvalidDataException("The file is empty.");

            // build all nodes FIRST: if the file is bad, your graph stays as it is
            var loaded = graph.Nodes.Select(CreateNode).ToList();

            Links.Clear();
            DataLinks.Clear();
            Nodes.Clear();
            foreach (var node in loaded) Nodes.Add(node);

            _history.Clear();   // no undo back into the old graph
            FilePath = path;
            RefreshFlowPins();
        }

        private static NodeVm CreateNode(NodeData data)
        {
            var type = Type.GetType($"Subassembly_Editor.Nodes.Vm.{data.Type}");
            if (type is null || !type.IsSubclassOf(typeof(NodeVm)))
                throw new InvalidDataException($"Unknown node type: {data.Type}");

            var node = (NodeVm)Activator.CreateInstance(type)!;
            foreach (var p in node.SavedProperties())
                if (data.Values.TryGetValue(p.Name, out var value))
                    p.SetValue(node, value.Deserialize(p.PropertyType));
            return node;
        }
    }
}