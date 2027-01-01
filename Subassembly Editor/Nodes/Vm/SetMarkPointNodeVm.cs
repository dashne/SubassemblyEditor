using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>Marks a point; another subassembly gets it with "Get Mark Point".</summary>
    public class SetMarkPointNodeVm : SubassemblyNodeVm
    {
        private string _point = "", _markName = "Mark1";
        private IReadOnlyList<string> _points = [];

        public SetMarkPointNodeVm()
        {
            Title = "Set Mark Point SM1";
            PointPin = new(this, type: PinTypes.Point);
            PointPin.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected)) Refresh();
            };
        }

        public PinVm PointPin { get; }

        /// <summary>The points before this node.</summary>
        public IReadOnlyList<string> Points => _points;

        public string Point
        {
            get => _point;
            set
            {
                if (value is null || value == _point) return;
                SetProperty(ref _point, value);
                Refresh();
            }
        }

        public string MarkName
        {
            get => _markName;
            set
            {
                if (value is null || value == _markName) return;
                SetProperty(ref _markName, value);
                Refresh();
            }
        }

        public override void ShowEarlier(IReadOnlyList<string> points, IReadOnlyList<string> links)
        {
            if (_points.SequenceEqual(points)) return;
            _points = [.. points];
            OnPropertyChanged(nameof(Points));
            OnPropertyChanged(nameof(Point));   // select it again in the new list
            Refresh();
        }

        public override void Rename(IReadOnlyDictionary<string, string> points, IReadOnlyDictionary<string, string> links)
        {
            if (points.TryGetValue(Point, out var point)) Point = point;
        }

        private string Marked => PointPin.IsConnected ? PointPin.Source : Point;

        public override string Summary => $"{Marked} as {MarkName}";

        public override string Warning =>
            string.IsNullOrWhiteSpace(MarkName) ? "Type the mark name"
            : Marked.Length == 0 ? "Choose the point to mark"
            : !PointPin.IsConnected && !Points.Contains(Point) ? $"Not before this node: {Point}"
            : "";

        private void Refresh()
        {
            OnPropertyChanged(nameof(Summary));
            OnPropertyChanged(nameof(Warning));
            OnPropertyChanged(nameof(HasWarning));
        }

        public override Core.Node ToCore(string? next, string? nextNo) => new Core.SetMarkPointNode
        {
            Id = Id,
            Next = next,
            Point = Marked,
            MarkName = MarkName.Trim()
        };

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            $"{Marked} marked as {MarkName}";
    }
}