using System;
using System.Collections.Generic;
using System.Text;
using Subassembly_Editor.Debugging;
using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    public class PointNodeVm : SubassemblyNodeVm
    {
        public PointNodeVm()
        {
            Title = "Point P2";
            DxPin = new(this); DyPin = new(this); AnglePin = new(this);
            DistancePin = new(this); SlopePin = new(this);
            PointPin = new(this, isOutput: true, PinTypes.Point);
            LinkPin = new(this, isOutput: true, PinTypes.Link);
            FromPin = new(this, type: PinTypes.Point);
            CodePin = new(this, type: PinType.Text);
            LinkCodePin = new(this, type: PinType.Text);

            // refresh the collapsed text when a wired value changes
            foreach (var pin in new[] { FromPin, AnglePin, SlopePin, DistancePin, DxPin, DyPin })
                pin.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected))
                    {
                        OnPropertyChanged(nameof(Summary));
                        RefreshWarning();
                        RefreshLink();
                    }
                };
        }

        /// <summary>An auxiliary point: no point code and no link code. Set when the node is made.</summary>
        public bool IsAuxiliary { get; set; }
        public bool UsesCodes => !IsAuxiliary;
        // an auxiliary link has no output pin yet: Core gives it its own name
        public bool ShowsLinkOutput => HasLink;

        public PinVm DxPin { get; }
        public PinVm DyPin { get; }
        public PinVm AnglePin { get; }
        public PinVm DistancePin { get; }
        public PinVm SlopePin { get; }
        public PinVm PointPin { get; }
        public PinVm LinkPin { get; }
        public PinVm FromPin { get; }
        public PinVm CodePin { get; }
        public PinVm LinkCodePin { get; }

        public IReadOnlyList<string> Types { get; } =
        [
            "Angle and Delta X", "Angle and Delta Y", "Angle and Distance",
            "Delta X and Delta Y", "Delta X on Surface", "Interpolate Point",
            "Slope and Delta X", "Slope and Delta Y", "Slope to Surface"
        ];

        // Sample list; later it will hold the points that come before this node
        // "Origin" + the points before this node; the editor fills it
        private IReadOnlyList<string> _points = ["Origin"];
        public IReadOnlyList<string> Points
        {
            get => _points;
            set
            {
                if (_points.SequenceEqual(value)) return;
                _points = value;
                OnPropertyChanged(nameof(Points));

                // select the values again in the new lists
                OnPropertyChanged(nameof(From));
                OnPropertyChanged(nameof(ReferencePoints));
                OnPropertyChanged(nameof(ReferencePoint));
                OnPropertyChanged(nameof(DestinationPoints));
                OnPropertyChanged(nameof(DestinationPoint));
                RefreshWarning();
            }
        }

        // for the angle types: "None" + the points before this node (the Origin is not a point)
        public const string NoReference = "None";
        public IReadOnlyList<string> ReferencePoints => [NoReference, .. Points.Where(p => p != "Origin")];

        // for Interpolate Point: the points before this node (the Origin is not a point)
        public IReadOnlyList<string> DestinationPoints => [.. Points.Where(p => p != "Origin")];

        public override string Warning
        {
            get
            {
                var missing = new List<string>();
                if (!FromPin.IsConnected && !Points.Contains(From)) missing.Add(From);
                if (UsesAngle && !ReferencePoints.Contains(ReferencePoint)) missing.Add(ReferencePoint);
                if (UsesInterpolate && DestinationPoint.Length > 0 && !DestinationPoints.Contains(DestinationPoint))
                    missing.Add(DestinationPoint);

                var problems = new List<string>();
                if (missing.Count > 0) problems.Add($"Not before this node: {string.Join(", ", missing.Distinct())}");
                if (UsesInterpolate && DestinationPoint.Length == 0) problems.Add("Choose a To point");
                if (UsesOffsetTarget && !OffsetTargets.Contains(OffsetTarget)) problems.Add($"No offset target: {OffsetTarget}");
                if (UsesElevationTarget && !ElevationTargets.Contains(ElevationTarget)) problems.Add($"No elevation target: {ElevationTarget}");
                if (UsesSurfaceTarget && SurfaceTarget == NoTarget) problems.Add("Choose a surface target");
                else if (UsesSurfaceTarget && !SurfaceTargets.Contains(SurfaceTarget)) problems.Add($"No surface target: {SurfaceTarget}");
                return string.Join("; ", problems);
            }
        }

        private void RefreshWarning()
        {
            OnPropertyChanged(nameof(Warning));
            OnPropertyChanged(nameof(HasWarning));
        }

        private string _type = "Delta X and Delta Y";
        private string _from = "Origin";
        private string _referencePoint = NoReference;
        private string _destinationPoint = "";
        private bool _reverseAngle, _reverseSlope;
        private string _dx = "3", _dy = "0", _angle = "45", _distance = "2.5",
                       _slope = "-2%", _interpolate = "0.5", _code = "Crown", _linkCode = "Top";
        private bool _addLink = true;

        public string Type
        {
            get => _type;
            set
            {
                SetProperty(ref _type, value);
                OnPropertyChanged("");   // refresh every binding: visible rows depend on the type
            }
        }

        public string From
        {
            get => _from;
            set { if (value is null) return; SetProperty(ref _from, value); OnPropertyChanged(nameof(Summary)); RefreshWarning(); RefreshLink(); }
        }
        public string ReferencePoint
        {
            get => _referencePoint;
            // older saved files say "Origin", which means the same as "None"
            set { if (value is null) return; SetProperty(ref _referencePoint, value == "Origin" ? NoReference : value); RefreshWarning(); }
        }
        public string DestinationPoint
        {
            get => _destinationPoint;
            // older saved files may say "Origin", which is not a point
            set { if (value is null) return; SetProperty(ref _destinationPoint, value == "Origin" ? "" : value); RefreshWarning(); }
        }
        [Formula] public string Dx { get => _dx; set { SetProperty(ref _dx, value); OnPropertyChanged(nameof(Summary)); } }
        [Formula] public string Dy { get => _dy; set { SetProperty(ref _dy, value); OnPropertyChanged(nameof(Summary)); } }
        [Formula] public string Angle { get => _angle; set { SetProperty(ref _angle, value); OnPropertyChanged(nameof(Summary)); } }
        [Formula] public string Distance { get => _distance; set { SetProperty(ref _distance, value); OnPropertyChanged(nameof(Summary)); } }
        [Formula] public string Slope { get => _slope; set { SetProperty(ref _slope, value); OnPropertyChanged(nameof(Summary)); } }
        [Formula] public string InterpolateParameter { get => _interpolate; set => SetProperty(ref _interpolate, value); }
        public bool ReverseAngle { get => _reverseAngle; set => SetProperty(ref _reverseAngle, value); }
        public bool ReverseSlope { get => _reverseSlope; set => SetProperty(ref _reverseSlope, value); }
        [CodeList] public string Code { get => _code; set => SetProperty(ref _code, value); }
        // what the user wants; it is kept (and saved) even while a link is not possible
        public bool AddLink { get => _addLink; set { SetProperty(ref _addLink, value); RefreshLink(); } }

        // no link can be made when the point starts from the Origin
        public bool CanAddLink => FromPin.IsConnected || From != "Origin";

        // what really happens: the check box, the link rows and the run use this
        public bool HasLink { get => AddLink && CanAddLink; set => AddLink = value; }

        private void RefreshLink()
        {
            OnPropertyChanged(nameof(CanAddLink));
            OnPropertyChanged(nameof(HasLink));
            OnPropertyChanged(nameof(ShowsLinkOutput));
        }
        [CodeList] public string LinkCode { get => _linkCode; set => SetProperty(ref _linkCode, value); }

        // Which rows each type needs (same rules as SEdit.Core)
        public bool UsesAngle => Type.StartsWith("Angle");
        public bool UsesDistance => Type == "Angle and Distance";
        public bool UsesSlope => Type.StartsWith("Slope");
        public bool UsesReverseSlope => Type == "Slope to Surface";
        public bool UsesInterpolate => Type == "Interpolate Point";
        public bool UsesDx => Type is "Delta X and Delta Y" or "Angle and Delta X" or "Delta X on Surface"
                                   or "Slope and Delta X";
        public bool UsesDy => Type is "Delta X and Delta Y" or "Angle and Delta Y"
                                   or "Slope and Delta Y";
        // only the types that Export can write (Composer sample needed for more)
        public bool UsesOffsetTarget => Type is "Angle and Delta X" or "Slope and Delta X" or "Delta X on Surface";
        public bool UsesElevationTarget => Type is "Angle and Delta Y" or "Slope and Delta X";
        public bool UsesSurfaceTarget => Type is "Delta X on Surface" or "Slope to Surface";
        // wired field: show the wired value; otherwise the typed value
        private static string Shown(PinVm pin, string typed) => pin.IsConnected ? pin.Source : typed;
        public override string Summary
        {
            get
            {
                var parts = new List<string>();
                if (UsesAngle) parts.Add($"∠ {Shown(AnglePin, Angle)}");
                if (UsesSlope) parts.Add($"slope {Shown(SlopePin, Slope)}");
                if (UsesDistance) parts.Add($"dist {Shown(DistancePin, Distance)}");
                if (UsesDx) parts.Add($"Δx {Shown(DxPin, Dx)}");
                if (UsesDy) parts.Add($"Δy {Shown(DyPin, Dy)}");
                if (UsesOffsetTarget && OffsetTarget != NoTarget) parts.Add($"offset → {OffsetTarget}");
                if (UsesElevationTarget && ElevationTarget != NoTarget) parts.Add($"elev → {ElevationTarget}");
                if (UsesSurfaceTarget && SurfaceTarget != NoTarget) parts.Add($"surface → {SurfaceTarget}");
                return $"from {Shown(FromPin, From)} · {string.Join(", ", parts)}";
            }
        }
        public override string OutputText => Id;   // "Point P2" gives "P2"
        public override string PointName => OutputText;
        public override IEnumerable<(string Name, string Text)> DebugPoints(string stepText, Core.Result result,
            Core.BaselineValues baseline) => [(OutputText, stepText)];
        public override void ShowTargets(IReadOnlyList<string> offsets, IReadOnlyList<string> elevations,
                                         IReadOnlyList<string> surfaces) =>
            (OffsetTargets, ElevationTargets, SurfaceTargets) = (offsets, elevations, surfaces);
        // "Point P2" makes "L2"; "AuxPoint AP2" makes "AL2"
        public override string LinkName => IsAuxiliary ? "AL" + Id[2..] : "L" + Id[1..];
        public override bool HasAnyLink => HasLink;
        public override bool MakesLink => HasLink && !IsAuxiliary;   // a Shape cannot use an auxiliary link
        public override string TextFor(PinVm pin) => pin == LinkPin ? LinkName : OutputText;



        public override void ShowEarlier(IReadOnlyList<string> points, IReadOnlyList<string> links) =>
            Points = ["Origin", .. points];

        public override void Rename(IReadOnlyDictionary<string, string> points, IReadOnlyDictionary<string, string> links)
        {
            if (points.TryGetValue(From, out var from)) From = from;
            if (points.TryGetValue(ReferencePoint, out var reference)) ReferencePoint = reference;
            if (points.TryGetValue(DestinationPoint, out var to)) DestinationPoint = to;
        }

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            (IsAuxiliary ? result.AuxiliaryPoints : result.Points).LastOrDefault(p => p.Name == made.Id) is { } p ? DebugRun.Describe(p.X, p.Y, baseline) : "";

        public override Core.Node ToCore(string? next, string? nextNo)
        {
            var point = ToCorePoint(next);
            if (!IsAuxiliary) return point with
            {
                Code = Value(CodePin, Code),
                LinkCode = HasLink ? Value(LinkCodePin, LinkCode) : null,
                LinkId = HasLink ? LinkName : null,   // without it Core names the link "P2", not "L2"
            };

            // the same geometry, as an auxiliary point
            return new Core.AuxiliaryPointNode
            {
                Id = point.Id,
                Next = point.Next,
                AddLink = HasLink,
                GeometryType = point.GeometryType,
                From = point.From,
                ReferencePoint = point.ReferencePoint,
                DestinationPoint = point.DestinationPoint,
                ReverseAngleReference = point.ReverseAngleReference,
                ReverseSlopeDirection = point.ReverseSlopeDirection,
                InterpolateParameter = point.InterpolateParameter,
                Dx = point.Dx,
                Dy = point.Dy,
                Angle = point.Angle,
                Distance = point.Distance,
                Slope = point.Slope,
                Code = null,
                LinkCode = null,
                OffsetTarget = point.OffsetTarget,
                ElevationTarget = point.ElevationTarget,
                SurfaceTarget = point.SurfaceTarget,
            };
        }

        private Core.PointNode ToCorePoint(string? next) => new()
        {
            Id = Id,
            Next = next,
            GeometryType = Type,
            From = NotOrigin(Value(FromPin, From)),
            ReferencePoint = UsesAngle && ReferencePoint != NoReference ? NotOrigin(ReferencePoint) : null,
            DestinationPoint = UsesInterpolate && DestinationPoint.Length > 0 ? DestinationPoint : null,
            ReverseAngleReference = ReverseAngle,
            ReverseSlopeDirection = UsesReverseSlope && ReverseSlope,
            InterpolateParameter = InterpolateParameter,
            // only the fields this type uses: a Slope that is not null changes the type
            // Slope to Surface has no Delta X; the .pkt still needs a length for Composer's Layout mode
            Dx = UsesDx ? Value(DxPin, Dx) : Type == "Slope to Surface" ? "3" : "0",
            Dy = UsesDy ? Value(DyPin, Dy) : "0",
            Angle = UsesAngle ? Value(AnglePin, Angle) : null,
            Distance = UsesDistance ? Value(DistancePin, Distance) : null,
            Slope = UsesSlope ? Percent(Value(SlopePin, Slope)) : null,
            OffsetTarget = UsesOffsetTarget && OffsetTarget != NoTarget ? OffsetTarget : null,
            ElevationTarget = UsesElevationTarget && ElevationTarget != NoTarget ? ElevationTarget : null,
            SurfaceTarget = UsesSurfaceTarget && SurfaceTarget != NoTarget ? SurfaceTarget : null,
        };

        public const string NoTarget = "(none)";

        private IReadOnlyList<string> _offsetTargets = [NoTarget], _elevationTargets = [NoTarget];
        private string _offsetTarget = NoTarget, _elevationTarget = NoTarget;

        public IReadOnlyList<string> OffsetTargets
        {
            get => _offsetTargets;
            internal set
            {
                if (_offsetTargets.SequenceEqual(value)) return;
                _offsetTargets = value;
                OnPropertyChanged(nameof(OffsetTargets));
                OnPropertyChanged(nameof(OffsetTarget));   // select it again in the new list
                RefreshWarning();
            }
        }
        public IReadOnlyList<string> ElevationTargets
        {
            get => _elevationTargets;
            internal set
            {
                if (_elevationTargets.SequenceEqual(value)) return;
                _elevationTargets = value;
                OnPropertyChanged(nameof(ElevationTargets));
                OnPropertyChanged(nameof(ElevationTarget));
                RefreshWarning();
            }
        }
        private IReadOnlyList<string> _surfaceTargets = [NoTarget];
        private string _surfaceTarget = NoTarget;

        public IReadOnlyList<string> SurfaceTargets
        {
            get => _surfaceTargets;
            internal set
            {
                if (_surfaceTargets.SequenceEqual(value)) return;
                _surfaceTargets = value;
                OnPropertyChanged(nameof(SurfaceTargets));
                OnPropertyChanged(nameof(SurfaceTarget));
                RefreshWarning();
            }
        }
        [TargetName]
        public string SurfaceTarget
        {
            get => _surfaceTarget;
            set { if (value is null) return; SetProperty(ref _surfaceTarget, value); OnPropertyChanged(nameof(Summary)); RefreshWarning(); }
        }
        [TargetName]
        public string OffsetTarget
        {
            get => _offsetTarget;
            set { if (value is null) return; SetProperty(ref _offsetTarget, value); OnPropertyChanged(nameof(Summary)); RefreshWarning(); }
        }
        [TargetName]
        public string ElevationTarget
        {
            get => _elevationTarget;
            set { if (value is null) return; SetProperty(ref _elevationTarget, value); OnPropertyChanged(nameof(Summary)); RefreshWarning(); }
        }
    }
}