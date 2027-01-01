using Subassembly_Editor.Nodes.Vm;
using Subassembly_Editor.Options;
using Subassembly_Editor.Parameters;
using System.ComponentModel;
using System.Windows;

namespace Subassembly_Editor.Vm
{
    /// <summary>The node editor for subassemblies: points and links, parameters, preview, debug and .pkt.</summary>
    public partial class SubassemblyEditorViewModel : NodeEditorViewModel
    {
        public SideVm Side { get; } = new();
        public PreviewDataVm PreviewData { get; } = new();
        public ParametersVm Parameters { get; } = new();
        private TargetsVm? _targetParameters;
        public TargetsVm TargetParameters => _targetParameters ??= new(() => Parameters.Models.Select(p => p.Name));
        public PreviewSettings PreviewSettings { get; } = PreviewSettings.Load();

        protected override IReadOnlyList<NodeKind> Kinds => NodeCatalog.All;

        public SubassemblyEditorViewModel()
        {
            if (DesignerProperties.GetIsInDesignMode(new DependencyObject()))
                AddSampleNodes();

            WatchEdits();        // Side and parameters
            StartEditing();

            Side.PropertyChanged += (_, _) => GraphChanged();
            PreviewData.PropertyChanged += (_, _) => GraphChanged();
            Parameters.Changed += GraphChanged;
            TargetParameters.Changed += GraphChanged;
            WatchTargets();
            RequestPreview();
        }

        private void AddSampleNodes()
        {
            var p2 = new PointNodeVm { Location = new Point(360, 60) };
            var p3 = new PointNodeVm { Title = "Point P3", Type = "Angle and Distance", Location = new Point(700, 140) };
            var number = new NumberNodeVm { Location = new Point(40, 220) };
            Nodes.Add(p2);
            Nodes.Add(p3);
            Nodes.Add(new PointNodeVm { Title = "Point P4", Location = new Point(1040, 60) });
            Nodes.Add(number);

            Connect(p2, p3);
            ConnectData(number.Output, p2.DxPin);
            Nodes.Add(new TextNodeVm { Location = new Point(40, 400) });
            Nodes.Add(new PropertyNodeVm { Location = new Point(360, 520) });
            Nodes.Add(new MethodNodeVm { Location = new Point(700, 520) });
            Nodes.Add(new PropertyNodeVm { Location = new Point(360, 720) });
            Nodes.Add(new MathNodeVm { Location = new Point(40, 620) });
            Nodes.Add(new MathNodeVm { Location = new Point(700, 720) });
        }

        // Point P2 makes the link "L2", so points and Link nodes share one row of numbers
        // the auxiliary nodes have their own row, for the AP and AL names
        protected override IReadOnlyList<string> NumberedWith(string prefix) => prefix switch
        {
            // "Intersection P" is the old name, still found in saved graphs
            "Point P" or "Link L" or "Surface Link L" or "Intersection Point P" or "Intersection P" or "Curve L" or "Fillet Arc L" or "Offset L" or "Mark Point P" or "Daylight Rounding L" =>
                ["Point P", "Link L", "Surface Link L", "Intersection Point P", "Intersection P", "Curve L", "Fillet Arc L", "Offset L", "Mark Point P", "Daylight Rounding L"],
            "AuxPoint AP" or "AuxLink AL" or "AuxSurface Link AL" or "AuxIntersection AP" or "AuxCurve AL" or "AuxMark Point AP" =>
                ["AuxPoint AP", "AuxLink AL", "AuxSurface Link AL", "AuxIntersection AP", "AuxCurve AL", "AuxMark Point AP"],
            _ => [prefix]
        };

        protected override void NodeChanged(NodeVm node, string? property)
        {
            if (!ScreenOnly.Contains(property ?? "")) GraphChanged();   // run again and redraw

            if (node is ShapeNodeVm shape && property == nameof(ShapeNodeVm.Pick))
                PickChanged(shape);

            if (node is OffsetNodeVm offset && property == nameof(OffsetNodeVm.Links))
                KeepNamesFree(offset);

            if (node is LoopNodeVm loop && property is nameof(LoopNodeVm.Links) or nameof(LoopNodeVm.Repetition)
                    or nameof(LoopNodeVm.SurfaceTarget))
                LoopChanged(loop);

            if (node is PointNodeVm point && property == nameof(PointNodeVm.HasLink))
            {
                if (!point.HasLink) DisconnectData(point.LinkPin);
                RefreshLists();   // a link appeared or disappeared
            }
            if (property == nameof(SubassemblyNodeVm.PointNames)) RefreshLists();   // a point got a new name
            if (property == nameof(SubassemblyNodeVm.Defines)) RefreshLists();      // a variable changed

            // a new variable type drops the wires that no longer fit
            if (node is VariableNodeVm variable && property == nameof(VariableNodeVm.TypeName))
                foreach (var wire in DataLinks.Where(l => (l.From == variable.Output || l.To == variable.ValuePin)
                                                          && !l.To.Accepts(l.From.Type)).ToList())
                    RemoveData(wire);

            if (node is SourceNodeVm source && property == nameof(SourceNodeVm.Property))
                foreach (var wire in DataLinks.Where(l => l.From == source.Output && !l.To.Accepts(l.From.Type)).ToList())
                    RemoveData(wire);

            // a new output type drops the wires that no longer fit
            if (node is PropertyNodeVm changed && property == nameof(PropertyNodeVm.Property))
                foreach (var wire in DataLinks.Where(l => l.From == changed.Output && !l.To.Accepts(l.From.Type)).ToList())
                    RemoveData(wire);
        }

        // an offset takes more numbers when you choose more links: move it if a later node has them
        private void KeepNamesFree(OffsetNodeVm offset)
        {
            if (_replaying || !int.TryParse(offset.Id.TrimStart('L'), out int first)) return;
            const string prefix = "Offset L";
            if (!IsTaken(prefix, first, offset.Numbers, offset)) return;

            _system++;   // not typed by the user: no undo step of its own
            offset.Title = NextTitle(prefix);
            _system--;
        }

        // ---- a loop takes a block of numbers from the same row as the points ----
        private readonly Dictionary<LoopNodeVm, (IReadOnlyList<string> Points, IReadOnlyList<string> Links)> _loopNames = [];

        protected override void Prepare(NodeVm node)
        {
            if (node is LoopNodeVm loop) GiveNumbers(loop);
        }

        private bool _numbering;

        // the next free numbers
        private void GiveNumbers(LoopNodeVm loop, IEnumerable<NodeVm>? more = null)
        {
            const string prefix = "Point P";
            _system++;   // not typed by the user: no undo step of its own
            _numbering = true;   // First = 0 refreshes the lists: don't start again from there
            loop.First = 0;      // so it does not count itself
            loop.First = int.Parse(NextTitle(prefix, more)[prefix.Length..]);
            _numbering = false;
            _system--;
            _loopNames[loop] = (loop.PointNames, loop.LinkNames);
        }

        // more links or repeats: keep the numbers free, and give the other nodes the new names
        private void LoopChanged(LoopNodeVm loop)
        {
            if (loop.First == 0 || !Nodes.Contains(loop)) return;
            var (oldPoints, oldLinks) = _loopNames.GetValueOrDefault(loop, (loop.PointNames, loop.LinkNames));

            if (!_replaying && IsTaken("Point P", loop.First, loop.ReservedNumbers, loop)) GiveNumbers(loop);
            if (!loop.CanRename)   // the user is still typing
            {
                _loopNames[loop] = (oldPoints, oldLinks);
                return;
            }
            _loopNames[loop] = (loop.PointNames, loop.LinkNames);

            var points = oldPoints.Zip(loop.PointNames).ToDictionary(x => x.First, x => x.Second);
            if (oldPoints.Count > 0) points[oldPoints[^1]] = loop.EndPointName;   // the last point stays the last
            var links = oldLinks.Zip(loop.LinkNames).ToDictionary(x => x.First, x => x.Second);

            _system++;
            foreach (var other in Nodes.OfType<SubassemblyNodeVm>().Where(n => n != loop).ToList())
                other.Rename(points, links);
            _system--;
        }

        // tell every node which points and links exist before it
        protected override void RefreshLists()
        {
            // here all nodes of an opened file are in place, so the number is really free
            foreach (var loop in Nodes.OfType<LoopNodeVm>().ToList())
                if (loop.First == 0) { if (!_numbering) GiveNumbers(loop); }
                else _loopNames.TryAdd(loop, (loop.PointNames, loop.LinkNames));   // from an opened file

            var nodes = Nodes.OfType<SubassemblyNodeVm>().ToList();
            var makers = nodes.Where(n => n.PointNames.Count > 0 || n.HasAnyLink).ToList();
            var definers = nodes.Where(n => n.Defines != null).ToList();
            foreach (var node in nodes.Where(n => n.HasFlow))
            {
                node.ShowVariables([.. definers.Where(d => IsBefore(d, node)).Select(d => d.Defines!)]);
                var earlier = makers.Where(m => IsBefore(m, node)).ToList();
                node.ShowEarlier(
                    [.. earlier.SelectMany(m => m.PointNames)],
                    [.. earlier.Where(m => m.MakesLink).SelectMany(m => m.LinkNames)]);
                if (node is OffsetNodeVm offset)
                    offset.ShowCurved([.. earlier.Where(m => !m.HasStraightLinks).SelectMany(m => m.LinkNames)]);
                node.ShowAllLinks([.. earlier.Where(m => m.HasAnyLink).SelectMany(m => m.LinkNames)]);
            }
        }

        // copied points and links get new names, and the copies must use those
        protected override void Rename(List<NodeVm> copies)
        {
            var points = new Dictionary<string, string>();   // "P2" -> "P5"
            var links = new Dictionary<string, string>();    // "L2" -> "L5"
            foreach (var node in copies)
            {
                var named = node as SubassemblyNodeVm;
                var (old, oldLinks) = (named?.PointNames ?? [], named?.LinkNames ?? []);
                bool renamed = Renumber(node, copies);
                if (node is LoopNodeVm loop && IsTaken("Point P", loop.First, loop.ReservedNumbers, loop))
                {
                    GiveNumbers(loop, copies);
                    renamed = true;
                }
                if (!renamed || named == null) continue;

                foreach (var (was, now) in old.Zip(named.PointNames)) points[was] = now;
                foreach (var (was, now) in oldLinks.Zip(named.LinkNames)) links[was] = now;
            }
            foreach (var node in copies.OfType<SubassemblyNodeVm>()) node.Rename(points, links);
        }
    }
}