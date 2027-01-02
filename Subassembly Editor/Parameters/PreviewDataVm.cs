using System.Collections;
using System.ComponentModel;
using System.Globalization;
using SEdit.Core;
using WPFLib.Common;

namespace Subassembly_Editor.Parameters
{
    /// <summary>Sample corridor values. Only for preview and debugging, never exported.</summary>
    public class PreviewDataVm : ViewModelBase
    {
        /// <summary>What is written in the graph file. A new one holds the starting values.</summary>
        public sealed record Saved(double Elevation = 0, string Grade = "-0.5%", double Station = 100,
            double RegionStart = 0, double RegionEnd = 200, int TurnDirection = 0,
            double OriginOffset = 0, double OriginHeight = 0,
            Dictionary<string, string>? Slopes = null, bool CantDefined = false, int PivotType = 0,
            double TrackWidth = 0, double LeftRail = 0, double RightRail = 0);

        public Saved Snapshot() => new(_elevation, _grade, _station, _regionStart, _regionEnd,
            _turn, _offset, _height, Slopes(), _cantDefined, _pivot, _trackWidth, _leftRail, _rightRail);

        // set all at once: one by one, a setter could refuse a value because of an old one
        public void Load(Saved data)
        {
            (_elevation, _grade, _station) = (data.Elevation, data.Grade, data.Station);
            (_regionStart, _regionEnd, _turn) = (data.RegionStart, data.RegionEnd, data.TurnDirection);
            (_offset, _height) = (data.OriginOffset, data.OriginHeight);
            foreach (var (key, slope) in AllSlopes()) slope.Load(data.Slopes?.GetValueOrDefault(key));
            (_cantDefined, _pivot, _trackWidth) = (data.CantDefined, data.PivotType, data.TrackWidth);
            (_leftRail, _rightRail) = (data.LeftRail, data.RightRail);
            OnPropertyChanged("");   // refresh the whole panel
        }

        private double _elevation = 0.0, _station = 100, _regionStart, _regionEnd = 200, _offset, _height;
        private string _grade = "-0.5%";
        private int _turn;

        public double Elevation { get => _elevation; set => SetProperty(ref _elevation, value); }

        // text, so "%" can be typed; a bad entry is refused
        public string Grade
        {
            get => _grade;
            set
            {
                if (TryGrade(value, out _)) SetProperty(ref _grade, value);
                else OnPropertyChanged(nameof(Grade));
            }
        }
        public double GradeValue => TryGrade(_grade, out double grade) ? grade : 0;

        internal static bool TryGrade(string text, out double grade)
        {
            text = text.Trim();
            bool percent = text.EndsWith('%');
            if (!double.TryParse(text.TrimEnd('%'), NumberStyles.Float, CultureInfo.InvariantCulture, out grade) || !double.IsFinite(grade)) return false;
            if (percent) grade /= 100;
            return true;
        }

        public double Station
        {
            get => _station;
            set
            {
                SetProperty(ref _station, Math.Round(Math.Clamp(value, _regionStart, _regionEnd), 3));
                OnPropertyChanged(nameof(Station));   // corrects the box if the value was outside
            }
        }

        public double RegionStart
        {
            get => _regionStart;
            set
            {
                if (value < _regionEnd) { SetProperty(ref _regionStart, value); Station = _station; }
                else OnPropertyChanged(nameof(RegionStart));
            }
        }

        public double RegionEnd
        {
            get => _regionEnd;
            set
            {
                if (value > _regionStart) { SetProperty(ref _regionEnd, value); Station = _station; }
                else OnPropertyChanged(nameof(RegionEnd));
            }
        }

        public int TurnDirection
        {
            get => _turn;
            set { SetProperty(ref _turn, value); OnPropertyChanged(""); }   // refresh the three buttons
        }
        public bool IsTurnLeft { get => _turn == -1; set { if (value) TurnDirection = -1; } }
        public bool IsStraight { get => _turn == 0; set { if (value) TurnDirection = 0; } }
        public bool IsTurnRight { get => _turn == 1; set { if (value) TurnDirection = 1; } }

        public double OriginOffset { get => _offset; set => SetProperty(ref _offset, value); }
        public double OriginHeight { get => _height; set => SetProperty(ref _height, value); }

        // superelevation: one row of the panel for each lane and shoulder
        private IReadOnlyList<LaneVm>? _lanes;
        public IReadOnlyList<LaneVm> Lanes => _lanes ??=
        [
            Lane("Lane inside", "-2%"), Lane("Lane outside", "-2%"), Lane("Shoulder inside", "-3%"), Lane("Shoulder outside", "-3%")
        ];

        private LaneVm Lane(string name, string start)
        {
            void Changed() => OnPropertyChanged(nameof(Lanes));   // the preview runs again
            return new(name, new(start, Changed), new(start, Changed));
        }

        // with the names of SE: "LeftLI" ... "RightSO"
        private IEnumerable<(string Key, SlopeVm Slope)> AllSlopes()
        {
            string[] ends = ["LI", "LO", "SI", "SO"];
            return Lanes.SelectMany((lane, i) => new[] { ($"Left{ends[i]}", lane.Left), ($"Right{ends[i]}", lane.Right) });
        }

        // only the defined ones are written in the file
        private Dictionary<string, string> Slopes() =>
            AllSlopes().Where(x => x.Slope.IsDefined).ToDictionary(x => x.Key, x => x.Slope.Good);

        public SuperelevationValues Superelevation()
        {
            var all = AllSlopes().ToDictionary(x => x.Key, x => x.Slope);
            bool Has(string key) => all[key].IsDefined;
            double Of(string key) => Has(key) ? all[key].Value : 0;

            return new(Has("LeftLI"), Has("LeftLO"), Has("LeftSI"), Has("LeftSO"),
                Has("RightLI"), Has("RightLO"), Has("RightSI"), Has("RightSO"),
                Of("LeftLI"), Of("LeftLO"), Of("LeftSI"), Of("LeftSO"),
                Of("RightLI"), Of("RightLO"), Of("RightSI"), Of("RightSO"));
        }

        private bool _cantDefined;
        private int _pivot;
        private double _trackWidth, _leftRail, _rightRail;

        public bool CantDefined { get => _cantDefined; set => SetProperty(ref _cantDefined, value); }
        public int PivotType { get => _pivot; set => SetProperty(ref _pivot, value); }
        public double TrackWidth { get => _trackWidth; set => SetProperty(ref _trackWidth, value); }
        public double LeftRail { get => _leftRail; set => SetProperty(ref _leftRail, value); }
        public double RightRail { get => _rightRail; set => SetProperty(ref _rightRail, value); }

        public CantValues Cant() => new(_pivot, _leftRail, _rightRail, _trackWidth, _cantDefined);
    }

    public sealed record LaneVm(string Name, SlopeVm Left, SlopeVm Right);

    /// <summary>One superelevation value: "defined" and its slope. A bad entry gets a red border
    /// and the preview keeps the last good number.</summary>
    public sealed class SlopeVm(string start, Action changed) : ViewModelBase, INotifyDataErrorInfo
    {
        private bool _isDefined;
        private string _text = start, _good = start, _error = "";

        public bool IsDefined
        {
            get => _isDefined;
            set
            {
                if (value == _isDefined) return;
                SetProperty(ref _isDefined, value);
                if (!value) Show(_good);   // forget a bad entry
                changed();
            }
        }

        public string Text
        {
            get => _text;
            set
            {
                string text = value.Trim();
                SetProperty(ref _text, text);
                bool ok = PreviewDataVm.TryGrade(text, out _);
                SetError(ok ? "" : "Type a number, such as -2% or -0.02");
                if (!ok || text == _good) return;
                _good = text;
                changed();
            }
        }

        public string Good => _good;
        public double Value => PreviewDataVm.TryGrade(_good, out double slope) ? slope : 0;

        /// <summary>From the graph file; null: not defined.</summary>
        public void Load(string? saved)
        {
            _isDefined = saved != null;
            _good = saved != null && PreviewDataVm.TryGrade(saved, out _) ? saved : start;
            Show(_good);
            OnPropertyChanged(nameof(IsDefined));
        }

        private void Show(string text)
        {
            _text = text;
            SetError("");
            OnPropertyChanged(nameof(Text));
        }

        private void SetError(string error)
        {
            if (error == _error) return;
            _error = error;
            ErrorsChanged?.Invoke(this, new(nameof(Text)));
        }

        public bool HasErrors => _error.Length > 0;
        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;
        public IEnumerable GetErrors(string? property) =>
            HasErrors && property == nameof(Text) ? new[] { _error } : Array.Empty<string>();
    }
}