using System.Globalization;
using WPFLib.Common;

namespace Subassembly_Editor.Parameters
{
    /// <summary>Sample corridor values. Only for preview and debugging, never exported.</summary>
    public class PreviewDataVm : ViewModelBase
    {
        /// <summary>What is written in the graph file. A new one holds the starting values.</summary>
        public sealed record Saved(double Elevation = 100, string Grade = "-0.5%", double Station = 100,
            double RegionStart = 0, double RegionEnd = 200, int TurnDirection = 0,
            double OriginOffset = 0, double OriginHeight = 0);

        public Saved Snapshot() => new(_elevation, _grade, _station, _regionStart, _regionEnd,
            _turn, _offset, _height);

        // set all at once: one by one, a setter could refuse a value because of an old one
        public void Load(Saved data)
        {
            (_elevation, _grade, _station) = (data.Elevation, data.Grade, data.Station);
            (_regionStart, _regionEnd, _turn) = (data.RegionStart, data.RegionEnd, data.TurnDirection);
            (_offset, _height) = (data.OriginOffset, data.OriginHeight);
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

        private static bool TryGrade(string text, out double grade)
        {
            text = text.Trim();
            bool percent = text.EndsWith('%');
            if (!double.TryParse(text.TrimEnd('%'), NumberStyles.Float, CultureInfo.InvariantCulture, out grade)) return false;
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
    }
}