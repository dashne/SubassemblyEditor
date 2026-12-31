using Subassembly_Editor.Debugging;
using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>Gets a point that the assembly marked. From and the deltas are only for the preview.</summary>
    public class MarkPointNodeVm : SubassemblyNodeVm
    {
        private const string Origin = "Origin";

        private string _markName = "Mark1", _from = Origin;
        private string _dx = "3", _dy = "0", _code = "";

        public MarkPointNodeVm()
        {
            Title = "Mark Point P1";
            FromPin = new(this, type: PinTypes.Point);
            DxPin = new(this);
            DyPin = new(this);
            CodePin = new(this, type: PinType.Text);
            OutPin = new(this, isOutput: true, PinTypes.Point);

            // wires from the output show the new name
            PropertyChanged += (_, e) =>
            {
                if (e.PropertyName != nameof(Title)) return;
                OnPropertyChanged(nameof(PointName));
                OnPropertyChanged(nameof(PointNames));
                OnPropertyChanged(nameof(OutputText));
            };
            FromPin.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected)) Refresh();
            };
        }

        // an auxiliary point has no codes and is not part of the drawing
        public bool IsAuxiliary { get; set; }
        public bool UsesCodes => !IsAuxiliary;

        public PinVm FromPin { get; }
        public PinVm DxPin { get; }
        public PinVm DyPin { get; }
        public PinVm CodePin { get; }
        public PinVm OutPin { get; }

        // the Origin and the points before this node; the editor fills the list
        private IReadOnlyList<string> _points = [Origin];
        public IReadOnlyList<string> Points => _points;

        public override void ShowEarlier(IReadOnlyList<string> points, IReadOnlyList<string> links)
        {
            IReadOnlyList<string> all = [Origin, .. points];
            if (_points.SequenceEqual(all)) return;
            _points = all;
            OnPropertyChanged(nameof(Points));
            OnPropertyChanged(nameof(From));   // select it again in the new list
            Refresh();
        }

        public string MarkName { get => _markName; set { SetProperty(ref _markName, value); Refresh(); } }
        public string From
        {
            get => _from;
            set { if (value is null) return; SetProperty(ref _from, value); Refresh(); }
        }
        [Formula] public string Dx { get => _dx; set => SetProperty(ref _dx, value); }
        [Formula] public string Dy { get => _dy; set => SetProperty(ref _dy, value); }
        [CodeList] public string Code { get => _code; set => SetProperty(ref _code, value); }

        public override void Rename(IReadOnlyDictionary<string, string> points, IReadOnlyDictionary<string, string> links)
        {
            if (points.TryGetValue(From, out var from)) From = from;
        }

        // ---- names: "Mark Point P3" makes P3, "AuxMark Point AP3" makes AP3 ----
        public override string OutputText => Id;
        public override string PointName => Id;

        private string Source => FromPin.IsConnected ? FromPin.Source : From;
        public override string Summary => $"{MarkName} · from {Source}";

        public override string Warning
        {
            get
            {
                if (string.IsNullOrWhiteSpace(MarkName)) return "Type the mark name";
                return !FromPin.IsConnected && !Points.Contains(From) ? $"Not before this node: {From}" : "";
            }
        }

        private void Refresh()
        {
            OnPropertyChanged(nameof(Summary));
            OnPropertyChanged(nameof(Warning));
            OnPropertyChanged(nameof(HasWarning));
        }

        public override Core.Node ToCore(string? next, string? nextNo) => IsAuxiliary
            ? new Core.AuxiliaryMarkPointNode
            {
                Id = Id,
                PointId = Id,
                Next = next,
                MarkName = MarkName.Trim(),
                From = NotOrigin(Source),
                DeltaX = Value(DxPin, Dx),
                DeltaY = Value(DyPin, Dy)
            }
            : new Core.GetMarkPointNode
            {
                Id = Id,
                PointId = Id,   // without it Core gives the point another number
                Next = next,
                MarkName = MarkName.Trim(),
                GeometryType = "Delta X and Delta Y",
                From = NotOrigin(Source),
                Dx = Value(DxPin, Dx),
                Dy = Value(DyPin, Dy),
                Code = Value(CodePin, Code) is { Length: > 0 } code ? code : null
            };

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            Made(result).LastOrDefault(p => p.Name == Id) is { } p ? DebugRun.Describe(p.X, p.Y, baseline) : "";

        private IEnumerable<Core.Point> Made(Core.Result result) => IsAuxiliary ? result.AuxiliaryPoints : result.Points;

        public override IEnumerable<(string Name, string Text)> DebugPoints(string stepText, Core.Result result, Core.BaselineValues baseline) =>
            Made(result).Any(p => p.Name == Id) ? [(Id, stepText)] : [];
    }
}