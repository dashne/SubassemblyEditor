using SEdit.Core;
using Subassembly_Editor.Debugging;
using Subassembly_Editor.Nodes.Vm;
using System.IO;

namespace Subassembly_Editor.Vm
{
    // make the .pkt file for Civil 3D
    public partial class NodeEditorViewModel
    {
        // returns a text for the user; throws if the graph cannot be exported
        public string Export(string path)
        {
            var bytes = BuildPkt(Path.GetFileNameWithoutExtension(path), out var left);
            File.WriteAllBytes(path, bytes);

            return left.Count == 0 ? "Exported."
                : $"Exported.\n\nNot included, because the flow does not reach them: {string.Join(", ", left)}";
        }

        public byte[] BuildPkt(string toolName, out List<string> leftOut)
        {
            // two chains: we must not guess which one you mean
            var chains = Nodes.Where(n => n.HasFlow && !Links.Any(l => l.To == n) && Links.Any(l => l.From == n))
                .Select(n => n.Title).ToList();
            if (chains.Count > 1)
                throw new InvalidOperationException($"There are separate flows, starting at {string.Join(" and ", chains)}. Connect them first.");

            var start = FindStart() ?? throw new InvalidOperationException("There is nothing to export. Add a point first.");

            // check the graph as it is NOW (the Problems bar waits a moment after a change)
            UpdateProblems(Run(start));
            if (HasErrors)
                throw new InvalidOperationException("Fix these problems first:\n\n"
                    + string.Join("\n", Problems.Where(p => p.IsError).Select(p => p.Message)));

            var (graph, nodes, error) = DebugRun.Build(start, Links,
                [Parameter.CreateSide(Side.Value), .. Parameters.Models], PreviewTargets());

            if (graph == null) throw new InvalidOperationException(error);

            CheckLinkEnds(graph);
            CheckCodeLists(graph);
            leftOut = [.. Nodes.Where(n => n.HasFlow && !nodes.ContainsValue(n)).Select(n => n.Title)];

            return PktWriter.Write(graph, toolName);
        }



        // The .pkt keeps the preview values of targets measured from the subassembly origin,
        // but the Targets table keeps them from the corridor, so we convert a copy for the export.
        private List<TargetParameter> PreviewTargets()
        {
            var baseline = Baseline();
            double X(double offset) => Math.Round(baseline.XOf(offset), 3);
            double Y(double elevation) => Math.Round(baseline.YOf(elevation), 3);

            return [.. TargetParameters.Models.Select(t => t with
            {
                Value = t.Type == TargetParameterType.Offset ? X(t.Value) : Y(t.Value),
                SurfaceVertices = t.SurfaceVertices?.Select(v => v with { X = X(v.X), Y = Y(v.Y) }).ToList()
            })];
        }

        // a Civil 3D link joins two POINTS, and the origin is not one
        private static void CheckLinkEnds(Graph graph)
        {
            foreach (var link in graph.Nodes.OfType<LinkNode>())
                if (new[] { link.Start, link.End }.Any(end => end.Equals("Origin", StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException(
                        $"{link.Id}: a link cannot start or end at the Origin in Civil 3D. Make a point with Delta X 0 and Delta Y 0 and link to it.");
        }

        // The writer can use a String parameter only when it is the WHOLE code.
        // In a list it would write the name as plain text, so we stop instead.
        private static void CheckCodeLists(Graph graph)
        {
            var texts = graph.Parameters.Where(p => p.Type == ParamType.String)
                .Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var node in graph.Nodes)
            {
                string?[] codes = node switch
                {
                    PointNode p => [p.Code, p.LinkCode],
                    LinkNode l => [l.Code],
                    _ => []
                };
                foreach (var code in codes)
                    if (code != null && code.Contains(',') && code.Split(',').Any(item => texts.Contains(item.Trim())))
                        throw new InvalidOperationException(
                            $"{node.Id}: the code list \"{code}\" holds a parameter name. Export cannot write this yet; use the parameter alone.");
            }
        }
    }
}