using SEdit.Core;
using Subassembly_Editor.Nodes.Vm;
using Subassembly_Editor.Parameters;
using System.IO;
using System.Text.Json;

namespace Subassembly_Editor.Vm
{
    public partial class NodeEditorViewModel
    {
        private sealed record NodeData(string Type, Dictionary<string, JsonElement> Values);
        private sealed record FlowData(int From, int To, bool IsNo);
        private sealed record WireData(int From, string FromPin, int To, string ToPin);
        private sealed record GraphData(int Version, List<NodeData> Nodes,
                                                    List<FlowData>? Flow, List<WireData>? Wires, string? Side = null,
                                        List<Parameter>? Parameters = null,
                                        PreviewDataVm.Saved? PreviewData = null,
                                        List<TargetParameter>? Targets = null);

        private string _savedText = "";   // the graph as it was last saved

        public string? FilePath { get; private set; }
        public bool IsModified => Serialize() != _savedText;

        public void New()
        {
            StopDebug();   // another graph: nothing to stay on
            Links.Clear();
            DataLinks.Clear();
            Nodes.Clear();
            Side.Value = SASide.None;
            Parameters.Reset([]);
            TargetParameters.Reset([]);
            PreviewData.Load(new());
            ForgetEdits();   // another graph: nothing to undo
            FilePath = null;
            _savedText = Serialize();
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
            var graph = JsonSerializer.Deserialize<GraphData>(File.ReadAllText(path))
                        ?? throw new InvalidDataException("The file is empty.");

            // build everything FIRST: if the file is bad, your graph stays as it is
            var nodes = graph.Nodes.Select(CreateNode).ToList();
            var flow = (graph.Flow ?? [])
                .Select(f => new LinkVm(nodes[f.From], nodes[f.To], f.IsNo)).ToList();
            var wires = (graph.Wires ?? [])
                .Select(w => (new DataLinkVm(nodes[w.From].Pin(w.FromPin), nodes[w.To].Pin(w.ToPin)), int.MaxValue))
                .ToList();

            // check the parameters before the old graph is removed
            new ParametersVm().Reset(graph.Parameters ?? []);

            New();
            Parameters.Reset(graph.Parameters ?? []);
            TargetParameters.Reset(graph.Targets ?? []);
            PreviewData.Load(graph.PreviewData ?? new());   // an old file has none
            Restore(nodes, flow, wires);
            Side.Value = Enum.TryParse<SASide>(graph.Side, out var side) ? side : SASide.None;
            ForgetEdits();   // loading is not something to undo
            FilePath = path;
            _savedText = Serialize();
        }

        private string Serialize()
        {
            var nodes = Nodes.Select(node => new NodeData(
                node.GetType().Name,
                node.SavedProperties().ToDictionary(
                    p => p.Name,
                    p => JsonSerializer.SerializeToElement(p.GetValue(node), p.PropertyType)))).ToList();

            // a wire stores the NUMBER of each node in the list
            var flow = Links.Select(l => new FlowData(
                Nodes.IndexOf(l.From), Nodes.IndexOf(l.To), l.IsNo)).ToList();

            var wires = DataLinks.Select(w => new WireData(
                Nodes.IndexOf(w.From.Node), w.From.Node.PinName(w.From),
                Nodes.IndexOf(w.To.Node), w.To.Node.PinName(w.To))).ToList();

            var options = new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Serialize(new GraphData(2, nodes, flow, wires, Side.Value.ToString(), [.. Parameters.Models],
                PreviewData.Snapshot(), [.. TargetParameters.Models]), options);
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