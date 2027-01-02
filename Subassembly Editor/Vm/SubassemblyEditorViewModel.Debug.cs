using SEdit.Core;
using Subassembly_Editor.Debugging;
using Subassembly_Editor.Nodes.Vm;
using System.Globalization;
using WPFLib.Common;

namespace Subassembly_Editor.Vm
{
    public partial class SubassemblyEditorViewModel
    {
        private DebugRun? _run;
        private int _step = -1;
        private readonly List<LinkVm> _taken = [];
        private readonly List<DataLinkVm> _takenData = [];   // lit data wires
        private readonly List<NodeVm> _valueNodes = [];      // lit Number, Math... nodes
        private readonly List<LinkVm> _skipped = [];         // wires of the path not taken
        private bool _isPlaying;
        private int _playNumber;    // a new number stops the old play loop

        private NodeVm? _start;     // where the run began
        private NodeVm? _wanted;    // the node YOU stepped to; kept while the graph changes
        private int _wantedStep;
        private bool _stale;        // the graph changed, so the run is old

        public RelayCommand StepNextCommand => new(() =>
        {
            Pause();
            if (Ready()) ShowStep(Math.Min(_step + 1, _run!.Steps.Count - 1));
        });

        public RelayCommand StepBackCommand => new(() =>
        {
            Pause();
            if (_run != null && Ready()) ShowStep(Math.Max(_step - 1, 0));
        });

        public RelayCommand FirstStepCommand => new(() =>
        {
            Pause();
            if (Ready()) ShowStep(0);
        });

        public RelayCommand LastStepCommand => new(() =>
        {
            Pause();
            if (Ready()) ShowStep(_run!.Steps.Count - 1);
        });

        public RelayCommand PlayCommand => new(Play);

        // click a node while debugging: go to its step
        public RelayCommand<NodeVm> JumpCommand => new(node =>
        {
            if (_run == null || !Ready()) return;
            int step = _run!.Steps.FindIndex(s => s.Node == node);
            if (step < 0) return;   // the flow does not reach it
            Pause();
            ShowStep(step);
        });

        public RelayCommand StopDebugCommand => new(StopDebug);

        public bool IsPlaying { get => _isPlaying; private set => SetProperty(ref _isPlaying, value); }

        // start debugging, or bring the run up to date
        private bool Ready()
        {
            if (_run == null)
            {
                _start = FindStart();
                if (_start == null) return false;
                _run = Run(_start);
            }
            else Rerun();   // step through the graph as it is now

            return _run != null;
        }

        // one step every 0.7 seconds until the end; a second click pauses
        private async void Play()
        {
            if (IsPlaying) { Pause(); return; }
            if (!Ready()) return;

            // at the end: play again from the first step
            ShowStep(_step >= _run!.Steps.Count - 1 ? 0 : _step + 1);

            int mine = ++_playNumber;
            IsPlaying = true;
            while (true)
            {
                await Task.Delay(700);
                if (mine != _playNumber) return;   // paused or stopped

                Rerun();
                if (_run == null || _step >= _run.Steps.Count - 1) break;
                ShowStep(_step + 1);
            }
            IsPlaying = false;
        }

        private void Pause()
        {
            _playNumber++;
            IsPlaying = false;
        }

        public bool IsDebugging => _run != null;

        public string StepText => _run switch
        {
            null => "",
            { Steps.Count: 0 } => _run.Error,
            _ when _step < 0 => "",
            _ => $"Step {_step + 1} of {_run.Steps.Count} · {_run.Steps[_step].Node.Title}"
        };

        // the points made up to the current step
        public IReadOnlyList<DebugValue> DebugValues => _run == null || _step < 0 ? [] :
        [
            new DebugValue("Origin", DebugRun.Describe(0, 0, _run.Baseline)),
            .. _run.Steps.Take(_step + 1)
                .Select((step, i) => (step, i))
                .Where(x => x.step.Node.DebugState != DebugState.Error)
                .SelectMany(x => ((SubassemblyNodeVm)x.step.Node)
                    .DebugPoints(x.step.Text, _run.Result!, _run.Baseline)
                    .Select(p => new DebugValue(p.Name, p.Text, x.i == _step)))
        ];

        // the whole graph, run once
        private DebugRun Run(NodeVm start) =>
            DebugRun.Start(start, Links, [Parameter.CreateSide(Side.Value), .. Parameters.Models], Baseline(),
                TargetParameters.Models, IsLayoutMode, PreviewData.Superelevation(), PreviewData.Cant());

        // the sample corridor values from the Preview Data panel
        private BaselineValues Baseline() => new(
            PreviewData.Station, PreviewData.Elevation, PreviewData.RegionStart, PreviewData.RegionEnd,
            PreviewData.GradeValue, PreviewData.TurnDirection,
            PreviewData.OriginOffset, PreviewData.OriginHeight,
            Side.Value == SEdit.Core.SASide.Left);

        // you chose this step
        private void ShowStep(int step)
        {
            if (_run == null) return;
            if (step < 0 || _run.Steps.Count == 0) { RefreshBar(); return; }   // only an error to show

            _wanted = _run.Steps[step].Node;
            _wantedStep = step;
            Paint(step);
        }

        // mark the nodes and wires up to this step
        private void Paint(int step)
        {
            if (_run == null) return;
            ClearMarks();
            _step = step;

            for (int i = 0; i <= step; i++)
            {
                var (node, text) = _run.Steps[i];
                bool failed = _run.Error.Length > 0 && i == _run.Steps.Count - 1;
                node.DebugState = failed ? DebugState.Error : i == step ? DebugState.Now : DebugState.Done;
                node.DebugText = text;
                LightInputs(node, i == step, _run.Result!.Trace[i].Variables);

                // the wire that brought us to this node
                if (i > 0 && Links.FirstOrDefault(l => l.From == _run.Steps[i - 1].Node && l.To == node) is { } link)
                {
                    link.IsTaken = true;
                    _taken.Add(link);
                }
            }
            FadeSkipped(step);

            // show where the next step goes
            if (step + 1 < _run.Steps.Count) _run.Steps[step + 1].Node.DebugState = DebugState.Next;
            RefreshBar();
        }

        // after a Decision or a Switch, fade everything that only the other output leads to
        private void FadeSkipped(int step)
        {
            var visited = _run!.Steps.Select(s => s.Node).ToHashSet();

            foreach (var (node, text) in _run.Steps.Take(step + 1))
            {
                int? taken = node is DecisionNodeVm && text is "True" or "False" ? (text == "True" ? 0 : 1)
                    : node is SwitchNodeVm s && (text == "Default" || text.StartsWith("Case ")) ? s.OutputOf(text)
                    : null;
                if (taken is not { } output) continue;

                var todo = new Queue<LinkVm>(Links.Where(l => l.From == node && l.Output != output));
                while (todo.TryDequeue(out var link))
                {
                    if (link.IsSkipped) continue;
                    link.IsSkipped = true;
                    _skipped.Add(link);

                    if (visited.Contains(link.To)) continue;   // the two paths meet again here
                    link.To.DebugState = DebugState.Skipped;
                    _valueNodes.Add(link.To);                  // so the mark is cleared later
                    foreach (var next in Links.Where(l => l.From == link.To)) todo.Enqueue(next);
                }
            }
        }

        // the data that goes into this node: its wires and the value nodes behind them
        private void LightInputs(NodeVm node, bool isNow, IReadOnlyDictionary<string, double> variables)
        {
            foreach (var wire in DataLinks.Where(l => l.To.Node == node && !l.To.IsHidden))
            {
                if (!wire.IsTaken)
                {
                    wire.IsTaken = true;
                    _takenData.Add(wire);
                }

                wire.Value = NumberOn(wire, variables);

                var source = wire.From.Node;
                if (source.HasFlow) continue;   // a point has its own step

                source.DebugState = isNow ? DebugState.Now : DebugState.Done;
                _valueNodes.Add(source);
                LightInputs(source, isNow, variables);   // a Math node has inputs too
            }
        }

        // what the wire's expression is worth before this step runs; empty if it is not a number
        private string NumberOn(DataLinkVm wire, IReadOnlyDictionary<string, double> variables)
        {
            if (wire.From.Type != PinType.Number && wire.From.Type != PinType.Boolean) return "";

            double Look(string name)
            {
                if (variables.TryGetValue(name, out var value)) return value;   // parameters

                if (name.Split('.') is [var owner, var member and ("X" or "Y" or "Offset" or "Elevation")])
                {
                    var point = _run!.Result!.Points.LastOrDefault(p => p.Name.Equals(owner, StringComparison.OrdinalIgnoreCase));
                    bool origin = owner.Equals("Origin", StringComparison.OrdinalIgnoreCase);
                    if (point != null || origin)
                    {
                        double x = point?.X ?? 0, y = point?.Y ?? 0;
                        return member switch
                        {
                            "X" => x,
                            "Y" => y,
                            "Offset" => _run.Baseline.OffsetOf(x),
                            _ => _run.Baseline.ElevationOf(y)
                        };
                    }
                }
                throw new KeyNotFoundException(name);
            }

            try
            {
                double result = Expression.Compile(wire.From.Node.TextFor(wire.From))(Look);
                return result.ToString("0.###", CultureInfo.InvariantCulture);
            }
            catch (Exception ex) when (ex is FormatException or KeyNotFoundException or InvalidOperationException)
            {
                return "";   // the step itself shows the error
            }
        }

        // something that changes the result was edited
        protected override void GraphChanged()
        {
            if (_run != null) _stale = true;
            RequestPreview();
        }

        // run again and come back to the same node
        private void Rerun()
        {
            if (!_stale || _run == null) return;
            _stale = false;

            ClearMarks();   // the old marks, before the old run is gone
            _start = StartAbove(_start);
            if (_start == null) { StopDebug(); return; }
            _run = Run(_start);

            if (_run.Steps.Count == 0) { _step = -1; RefreshBar(); return; }
            Paint(WantedIndex());
        }

        // the first node of the old start's chain (you may have put a node in front of it)
        private NodeVm? StartAbove(NodeVm? node)
        {
            if (node == null || !Nodes.Contains(node)) return FindStart();

            var seen = new HashSet<NodeVm> { node };
            while (Links.FirstOrDefault(l => l.To == node) is { } wire && seen.Add(wire.From))
                node = wire.From;
            return node;
        }

        // where your node is in the new run; if the flow does not reach it, stay at the same step number
        private int WantedIndex()
        {
            var found = _run!.Steps
                .Select((s, i) => (s.Node, Index: i))
                .Where(x => x.Node == _wanted)
                .OrderBy(x => Math.Abs(x.Index - _wantedStep))
                .Select(x => (int?)x.Index)
                .FirstOrDefault();

            if (found is { } at) return _wantedStep = at;   // remember where it is now
            return Math.Min(_wantedStep, _run.Steps.Count - 1);
        }

        private void ClearMarks()
        {
            foreach (var step in _run?.Steps ?? [])
            {
                step.Node.DebugState = DebugState.None;
                step.Node.DebugText = "";
            }
            foreach (var link in _taken) link.IsTaken = false;
            _taken.Clear();
            foreach (var wire in _takenData) (wire.IsTaken, wire.Value) = (false, "");
            _takenData.Clear();
            foreach (var link in _skipped) link.IsSkipped = false;
            _skipped.Clear();
            foreach (var node in _valueNodes) node.DebugState = DebugState.None;
            _valueNodes.Clear();
        }

        private void StopDebug()
        {
            Pause();
            ClearMarks();
            _run = null;
            _step = -1;
            _start = _wanted = null;
            _wantedStep = 0;
            _stale = false;
            RefreshBar();
        }

        private void RefreshBar()
        {
            OnPropertyChanged(nameof(IsDebugging));
            OnPropertyChanged(nameof(StepText));
            OnPropertyChanged(nameof(DebugValues));
            RequestPreview();
        }
    }
}