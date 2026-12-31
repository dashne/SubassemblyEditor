using Subassembly_Editor.Debugging;
using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>A link that follows a surface target. It makes its two end points itself.</summary>
    public class SurfaceLinkNodeVm : SubassemblyNodeVm
    {
        private const string None = PointNodeVm.NoTarget;

        private string _surfaceTarget = None, _startOffsetTarget = None, _endOffsetTarget = None;
        private string _startX = "0", _endX = "3", _depth = "0", _layoutDepth = "0";
        private string _code = "Top", _startCode = "", _endCode = "";

        public SurfaceLinkNodeVm()
        {
            Title = "Surface Link L1";
            StartXPin = new(this); EndXPin = new(this); DepthPin = new(this);
            CodePin = new(this, type: PinType.Text);
            StartCodePin = new(this, type: PinType.Text);
            EndCodePin = new(this, type: PinType.Text);
            StartPointPin = new(this, isOutput: true, PinTypes.Point);
            EndPointPin = new(this, isOutput: true, PinTypes.Point);
            LinkPin = new(this, isOutput: true, PinTypes.Link);

            // the automatic point names come from the title
            PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Title)) RefreshNames(); };
            foreach (var pin in new[] { StartXPin, EndXPin, DepthPin })
                pin.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected))
                        OnPropertyChanged(nameof(Summary));
                };
        }

        // the auxiliary kind is the same node: no codes, AP and AL names
        public bool IsAuxiliary { get; set; }
        public bool UsesCodes => !IsAuxiliary;

        public PinVm StartXPin { get; }
        public PinVm EndXPin { get; }
        public PinVm DepthPin { get; }
        public PinVm CodePin { get; }
        public PinVm StartCodePin { get; }
        public PinVm EndCodePin { get; }
        public PinVm StartPointPin { get; }
        public PinVm EndPointPin { get; }
        public PinVm LinkPin { get; }

        // ---- targets ----
        private IReadOnlyList<string> _surfaces = [None], _offsets = [None];
        public IReadOnlyList<string> SurfaceTargets => _surfaces;
        public IReadOnlyList<string> OffsetTargets => _offsets;

        public override void ShowTargets(IReadOnlyList<string> offsets, IReadOnlyList<string> elevations,
                                         IReadOnlyList<string> surfaces)
        {
            if (_offsets.SequenceEqual(offsets) && _surfaces.SequenceEqual(surfaces)) return;
            (_offsets, _surfaces) = (offsets, surfaces);
            OnPropertyChanged(nameof(OffsetTargets));
            OnPropertyChanged(nameof(SurfaceTargets));
            // select the values again in the new lists
            OnPropertyChanged(nameof(SurfaceTarget));
            OnPropertyChanged(nameof(StartOffsetTarget));
            OnPropertyChanged(nameof(EndOffsetTarget));
            RefreshWarning();
        }

        [TargetName]
        public string SurfaceTarget
        {
            get => _surfaceTarget;
            set { if (value is null) return; SetProperty(ref _surfaceTarget, value); Refresh(); }
        }
        [TargetName]
        public string StartOffsetTarget
        {
            get => _startOffsetTarget;
            set { if (value is null) return; SetProperty(ref _startOffsetTarget, value); Refresh(); }
        }
        [TargetName]
        public string EndOffsetTarget
        {
            get => _endOffsetTarget;
            set { if (value is null) return; SetProperty(ref _endOffsetTarget, value); Refresh(); }
        }

        // an offset target gives the X itself
        public bool UsesStartX => StartOffsetTarget == None;
        public bool UsesEndX => EndOffsetTarget == None;

        // ---- values ----
        [Formula] public string StartX { get => _startX; set { SetProperty(ref _startX, value); OnPropertyChanged(nameof(Summary)); } }
        [Formula] public string EndX { get => _endX; set { SetProperty(ref _endX, value); OnPropertyChanged(nameof(Summary)); } }
        [Formula] public string Depth { get => _depth; set { SetProperty(ref _depth, value); OnPropertyChanged(nameof(Summary)); } }
        [Formula] public string LayoutDepth { get => _layoutDepth; set => SetProperty(ref _layoutDepth, value); }
        [CodeList] public string Code { get => _code; set => SetProperty(ref _code, value); }
        [CodeList] public string StartPointCode { get => _startCode; set => SetProperty(ref _startCode, value); }
        [CodeList] public string EndPointCode { get => _endCode; set => SetProperty(ref _endCode, value); }

        // ---- names: always P1, P2 ... and L1, L2 ... (Composer needs this form) ----
        // "Surface Link L3" makes the link L3 and the points P3 and P4
        // "AuxSurface Link AL3" makes the link AL3 and the points AP3 and AP4
        public override int Numbers => 2;
        private int Number => int.TryParse(Id.TrimStart('A', 'L'), out int n) ? n : 1;
        private string PointPrefix => IsAuxiliary ? "AP" : "P";
        public string StartPointName => $"{PointPrefix}{Number}";
        public string EndPointName => $"{PointPrefix}{Number + 1}";

        private void RefreshNames()
        {
            OnPropertyChanged(nameof(StartPointName));
            OnPropertyChanged(nameof(EndPointName));
            OnPropertyChanged(nameof(PointNames));
            OnPropertyChanged(nameof(OutputText));   // wires from the outputs show the new names
            Refresh();
        }

        // ---- what the editor asks every node ----
        public override IReadOnlyList<string> PointNames => [StartPointName, EndPointName];
        public override string LinkName => Id;
        public override bool HasStraightLinks => false;
        public override bool MakesLink => !IsAuxiliary;   // a Shape cannot use an auxiliary link
        public override string OutputText => Id;
        public override string TextFor(PinVm pin) =>
            pin == StartPointPin ? StartPointName : pin == EndPointPin ? EndPointName : LinkName;

        public override string Warning
        {
            get
            {
                if (SurfaceTarget == None) return "Choose a surface target";
                if (!SurfaceTargets.Contains(SurfaceTarget)) return $"No surface target: {SurfaceTarget}";
                if (!OffsetTargets.Contains(StartOffsetTarget)) return $"No offset target: {StartOffsetTarget}";
                if (!OffsetTargets.Contains(EndOffsetTarget)) return $"No offset target: {EndOffsetTarget}";
                return "";
            }
        }

        private static string Shown(PinVm pin, string typed) => pin.IsConnected ? pin.Source : typed;
        public override string Summary =>
            $"{(UsesStartX ? Shown(StartXPin, StartX) : StartOffsetTarget)} → {(UsesEndX ? Shown(EndXPin, EndX) : EndOffsetTarget)} · depth {Shown(DepthPin, Depth)}";

        private void Refresh()
        {
            OnPropertyChanged(nameof(Summary));
            OnPropertyChanged(nameof(UsesStartX));
            OnPropertyChanged(nameof(UsesEndX));
            RefreshWarning();
        }
        private void RefreshWarning()
        {
            OnPropertyChanged(nameof(Warning));
            OnPropertyChanged(nameof(HasWarning));
        }

        private static string? OrNone(string code) => code.Length > 0 ? code : null;

        public override Core.Node ToCore(string? next, string? nextNo) =>
            IsAuxiliary ? ToAuxiliary(next) : ToNormal(next);

        private Core.SurfaceLinkNode ToNormal(string? next) => new()
        {
            Id = Id,
            Next = next,
            LinkId = LinkName,   // without it Core picks its own number
            SurfaceTarget = SurfaceTarget == None ? "" : SurfaceTarget,
            StartX = Value(StartXPin, StartX),
            EndX = Value(EndXPin, EndX),
            StartOffsetTarget = StartOffsetTarget == None ? null : StartOffsetTarget,
            EndOffsetTarget = EndOffsetTarget == None ? null : EndOffsetTarget,
            Depth = Value(DepthPin, Depth),
            DepthForLayoutMode = LayoutDepth,
            StartPointName = StartPointName,
            EndPointName = EndPointName,
            StartPointCode = OrNone(Value(StartCodePin, StartPointCode)),
            EndPointCode = OrNone(Value(EndCodePin, EndPointCode)),
            Code = Value(CodePin, Code)
        };

        private Core.AuxiliarySurfaceLinkNode ToAuxiliary(string? next) => new()
        {
            Id = Id,
            Next = next,
            SurfaceTarget = SurfaceTarget == None ? "" : SurfaceTarget,
            StartX = Value(StartXPin, StartX),
            EndX = Value(EndXPin, EndX),
            StartOffsetTarget = StartOffsetTarget == None ? null : StartOffsetTarget,
            EndOffsetTarget = EndOffsetTarget == None ? null : EndOffsetTarget,
            Depth = Value(DepthPin, Depth),
            DepthForLayoutMode = LayoutDepth,
            StartPointName = StartPointName,
            EndPointName = EndPointName,
        };

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            $"{StartPointName} → {EndPointName}";

        // the values panel: one row for each point
        public override IEnumerable<(string Name, string Text)> DebugPoints(string stepText, Core.Result result, Core.BaselineValues baseline) =>
            PointNames.Select(name => (name,
                (IsAuxiliary ? result.AuxiliaryPoints : result.Points).LastOrDefault(p => p.Name == name) is { } p ? DebugRun.Describe(p.X, p.Y, baseline) : ""));
    }
}