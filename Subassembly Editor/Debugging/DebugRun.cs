using SEdit.Core;
using Subassembly_Editor.Nodes.Vm;
using System.Globalization;
using static System.FormattableString;

namespace Subassembly_Editor.Debugging
{
    public sealed record DebugStep(NodeVm Node, string Text);

    /// <summary>Runs the flow once with SEdit.Core and keeps what happened at every step.</summary>
    public sealed class DebugRun
    {
        public List<DebugStep> Steps { get; } = [];
        public string Error { get; private set; } = "";
        public Result? Result { get; private set; }   // points and links for the preview
        public BaselineValues Baseline { get; private set; } = new();   // the values it ran with
        // problems that do not stop the run, such as a link that could not be made
        public string Issues => string.Join("; ", Result?.ExecutionIssues.Select(i => $"{i.NodeId}: {i.Message}") ?? []);

        public static DebugRun Start(NodeVm start, IReadOnlyCollection<LinkVm> links,
                                     List<Parameter> parameters, BaselineValues baseline,
                                     IReadOnlyList<TargetParameter> targets)
        {
            var run = new DebugRun { Baseline = baseline };

            // 1. the Core graph, the same one that is exported
            var (graph, nodes, problem) = Build(start, links, parameters, targets);
            run.Error = problem;
            if (graph == null) return run;
            var core = graph.Nodes;

            // 2. run it
            var (result, error) = Execute(graph, baseline);
            run.Error = error;
            if (result == null) return run;
            run.Result = result;

            // 3. keep what each step made
            for (int i = 0; i < result.Trace.Count; i++)
            {
                string id = result.Trace[i].NodeId;
                bool failed = run.Error.Length > 0 && i == result.Trace.Count - 1;
                string? next = i + 1 < result.Trace.Count ? result.Trace[i + 1].NodeId : null;

                string text = failed ? run.Error : core.First(n => n.Id == id) switch
                {
                    PointNode => PointText(result, id, baseline),
                    LinkNode l => $"{(l.Start.Length == 0 ? "Origin" : l.Start)} → {l.End}",
                    BranchNode { Then: null, Else: null } => "",
                    BranchNode b => next == b.Then ? "True" : "False",
                    _ => ""
                };
                if (!failed && result.ExecutionIssues.FirstOrDefault(x => x.NodeId == id) is { } issue)
                    text = issue.Message;
                run.Steps.Add(new DebugStep(nodes[id], text));
            }
            return run;
        }

        // turn every node that the flow can reach into a Core node
        public static (Graph? Graph, Dictionary<string, NodeVm> Nodes, string Error) Build(
            NodeVm start, IReadOnlyCollection<LinkVm> links, List<Parameter> parameters, IReadOnlyList<TargetParameter>? targets = null)
        {
            var nodes = new Dictionary<string, NodeVm>(StringComparer.OrdinalIgnoreCase);
            var core = new List<Node>();

            var todo = new Queue<NodeVm>([start]);
            var seen = new HashSet<NodeVm> { start };
            while (todo.TryDequeue(out var node))
            {
                if (!nodes.TryAdd(Id(node), node))
                    return (null, nodes, $"Two nodes are named {Id(node)}");
                core.Add(Convert(node, links));

                foreach (var link in links.Where(l => l.From == node))
                    if (seen.Add(link.To)) todo.Enqueue(link.To);
            }
            return (new Graph
            {
                Entry = Id(start),
                Nodes = core,
                Parameters = parameters,
                TargetParameters = [.. targets ?? []],
                Targets = [.. (targets ?? []).Select(t => t.Name)]
            }, nodes, "");
        }

        private static string _lastInput = "";
        private static (Result? Result, string Error) _lastOutput;

        // the same input gives the same output, so Core runs (and can throw) only after a real change
        private static (Result? Result, string Error) Execute(Graph graph, BaselineValues baseline)
        {
            string input = GraphJson.Save(graph) + baseline;   // the whole input as one text
            if (input == _lastInput) return _lastOutput;

            try
            {
                _lastOutput = (Executor.Run(graph, targets: TargetValues(graph, baseline), baseline: baseline), "");
            }
            catch (GraphException ex)
            {
                _lastOutput = (ex.PartialResult, ex.InnerException?.Message ?? ex.Message);
            }
            _lastInput = input;
            return _lastOutput;
        }
        // the preview values of the targets; a target that is off is not there at all
        private static Dictionary<string, Target> TargetValues(Graph graph, BaselineValues baseline) =>
            graph.TargetParameters.Where(t => t.IsEnabled).ToDictionary(
                t => t.Name,
                t => t.Type switch
                {
                    TargetParameterType.Offset => new Target(Offset: t.Value),
                    TargetParameterType.Elevation => new Target(Elevation: t.Value),
                    // Core wants X and Y from the origin
                    _ => new Target(
                        SurfaceVertices: t.SurfaceVertices?.Select(v => v with { X = baseline.XOf(v.X), Y = baseline.YOf(v.Y) }).ToList(),
                        SurfaceElevation: baseline.YOf(t.Value))
                },
                StringComparer.OrdinalIgnoreCase);

        // "Point P2" gives "P2"
        private static string Id(NodeVm node) => node.Title[(node.Title.LastIndexOf(' ') + 1)..];

        private static string PointText(Result result, string id, BaselineValues baseline) =>
            result.Points.LastOrDefault(p => p.Name == id) is { } p ? Describe(p.X, p.Y, baseline) : "";

        // X, Y from the subassembly origin; Offset, Elevation from the corridor
        public static string Describe(double x, double y, BaselineValues baseline) =>
            Invariant($"X {x:0.000}   Y {y:0.000}\nOffset {baseline.OffsetOf(x):0.000}   Elev {baseline.ElevationOf(y):0.000}");

        // a wired field gives the wired expression, otherwise the typed text
        private static string Value(PinVm pin, string typed) => pin.IsConnected ? pin.Source : typed;

        // Civil 3D has no point named "Origin": for it, an empty field means the origin
        private static string? NotOrigin(string point) =>
            point.Equals("Origin", StringComparison.OrdinalIgnoreCase) ? null : point;

        // "-2%" gives "-0.02"; in an expression "%" means remainder, so only a plain number is changed
        private static string Percent(string text) =>
            text.Trim() is [.. var number, '%']
            && double.TryParse(number, CultureInfo.InvariantCulture, out double value)
                ? Invariant($"{value / 100}")
                : text;

        private static Node Convert(NodeVm node, IReadOnlyCollection<LinkVm> links)
        {
            string? Target(bool isNo) =>
                links.FirstOrDefault(l => l.From == node && l.IsNo == isNo) is { } wire ? Id(wire.To) : null;

            return node switch
            {
                PointNodeVm p => new PointNode
                {
                    Id = Id(p),
                    Next = Target(false),
                    GeometryType = p.Type,
                    From = NotOrigin(Value(p.FromPin, p.From)),
                    ReferencePoint = p.UsesAngle && p.ReferencePoint != PointNodeVm.NoReference ? NotOrigin(p.ReferencePoint) : null,
                    DestinationPoint = p.UsesInterpolate && p.DestinationPoint.Length > 0 ? p.DestinationPoint : null,
                    ReverseAngleReference = p.ReverseAngle,
                    ReverseSlopeDirection = p.UsesReverseSlope && p.ReverseSlope,
                    InterpolateParameter = p.InterpolateParameter,
                    // only the fields this type uses: a Slope that is not null changes the type
                    // Slope to Surface has no Delta X; the .pkt still needs a length for Composer's Layout mode
                    Dx = p.UsesDx ? Value(p.DxPin, p.Dx) : p.Type == "Slope to Surface" ? "3" : "0",
                    Dy = p.UsesDy ? Value(p.DyPin, p.Dy) : "0",
                    Angle = p.UsesAngle ? Value(p.AnglePin, p.Angle) : null,
                    Distance = p.UsesDistance ? Value(p.DistancePin, p.Distance) : null,
                    Slope = p.UsesSlope ? Percent(Value(p.SlopePin, p.Slope)) : null,
                    Code = Value(p.CodePin, p.Code),
                    LinkCode = p.HasLink ? Value(p.LinkCodePin, p.LinkCode) : null,
                    OffsetTarget = p.UsesOffsetTarget && p.OffsetTarget != PointNodeVm.NoTarget ? p.OffsetTarget : null,
                    ElevationTarget = p.UsesElevationTarget && p.ElevationTarget != PointNodeVm.NoTarget ? p.ElevationTarget : null,
                    SurfaceTarget = p.UsesSurfaceTarget && p.SurfaceTarget != PointNodeVm.NoTarget ? p.SurfaceTarget : null,
                },
                LinkNodeVm l => new LinkNode
                {
                    Id = Id(l),
                    Next = Target(false),
                    Start = Value(l.StartPin, l.Start),
                    End = Value(l.EndPin, l.End),
                    Code = Value(l.CodePin, l.Code)
                },
                DecisionNodeVm d => new BranchNode
                {
                    Id = Id(d),
                    Condition = Value(d.ConditionPin, d.Condition),
                    Then = Target(false),
                    Else = Target(true)
                },
                _ => throw new NotSupportedException($"{node.Title} cannot be debugged yet")
            };
        }
    }
}