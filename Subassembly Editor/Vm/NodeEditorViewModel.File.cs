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
    }
}