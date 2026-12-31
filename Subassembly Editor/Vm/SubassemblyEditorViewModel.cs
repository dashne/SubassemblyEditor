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
            "Point P" or "Link L" or "Surface Link L" or "Intersection Point P" or "Intersection P" or "Curve L" or "Fillet Arc L" =>
                ["Point P", "Link L", "Surface Link L", "Intersection Point P", "Intersection P", "Curve L", "Fillet Arc L"],
            "AuxPoint AP" or "AuxLink AL" or "AuxSurface Link AL" or "AuxIntersection AP" or "AuxCurve AL" =>
                ["AuxPoint AP", "AuxLink AL", "AuxSurface Link AL", "AuxIntersection AP", "AuxCurve AL"],
            _ => [prefix]
        };

        protected override void NodeChanged(NodeVm node, string? property)
        {
            if (!ScreenOnly.Contains(property ?? "")) GraphChanged();   // run again and redraw

            if (node is ShapeNodeVm shape && property == nameof(ShapeNodeVm.Pick))
                PickChanged(shape);

            if (node is PointNodeVm point && property == nameof(PointNodeVm.HasLink))
            {
                if (!point.HasLink) DisconnectData(point.LinkPin);
                RefreshLists();   // a link appeared or disappeared
            }
            if (property == nameof(SubassemblyNodeVm.PointNames)) RefreshLists();   // a point got a new name

            // a new output type drops the wires that no longer fit
            if (node is PropertyNodeVm changed && property == nameof(PropertyNodeVm.Property))
                foreach (var wire in DataLinks.Where(l => l.From == changed.Output && !l.To.Accepts(l.From.Type)).ToList())
                    RemoveData(wire);
        }

        // tell every node which points and links exist before it
        protected override void RefreshLists()
        {
            var nodes = Nodes.OfType<SubassemblyNodeVm>().ToList();
            var makers = nodes.Where(n => n.PointNames.Count > 0 || n.HasAnyLink).ToList();
            foreach (var node in nodes.Where(n => n.HasFlow))
            {
                var earlier = makers.Where(m => IsBefore(m, node)).ToList();
                node.ShowEarlier(
                    [.. earlier.SelectMany(m => m.PointNames)],
                    [.. earlier.Where(m => m.MakesLink).Select(m => m.LinkName)]);
                node.ShowAllLinks([.. earlier.Where(m => m.HasAnyLink).Select(m => m.LinkName)]);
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
                var (old, link) = (named?.PointNames ?? [], named?.LinkName ?? "");
                if (!Renumber(node, copies) || named == null) continue;

                foreach (var (was, now) in old.Zip(named.PointNames)) points[was] = now;
                if (link.Length > 0) links[link] = named.LinkName;
            }
            foreach (var node in copies.OfType<SubassemblyNodeVm>()) node.Rename(points, links);
        }
    }
}