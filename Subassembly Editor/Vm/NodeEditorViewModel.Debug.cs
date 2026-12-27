using SEdit.Core;
using Subassembly_Editor.Debugging;
using Subassembly_Editor.Nodes.Vm;
using WPFLib.Common;

namespace Subassembly_Editor.Vm
{
    public partial class NodeEditorViewModel
    {
        private DebugRun? _run;
        private int _step = -1;
        private readonly List<LinkVm> _taken = [];

        public RelayCommand StepNextCommand => new(() =>
        {
            if (_run == null)
            {
                var start = FindStart();
                if (start == null) return;
                _run = Run(start);
            }
            ShowStep(Math.Min(_step + 1, _run.Steps.Count - 1));
        });

        public RelayCommand StepBackCommand => new(() => ShowStep(Math.Max(_step - 1, 0)));

        public RelayCommand StopDebugCommand => new(StopDebug);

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
            new DebugValue("Origin", "X 0.000   Y 0.000"),
            .. _run.Steps.Take(_step + 1)
                .Select((step, i) => (step, i))
                .Where(x => x.step.Node is PointNodeVm && x.step.Node.DebugState != DebugState.Error)
                .Select(x => new DebugValue(x.step.Node.OutputText, x.step.Text, x.i == _step))
        ];

        // the whole graph, run once
        private DebugRun Run(NodeVm start) =>
            DebugRun.Start(start, Links, [Parameter.CreateSide(Side.Value), .. Parameters.Models]);

        // a start node has no wire coming in; a chain wins over a lonely node, then the selected one
        private NodeVm? FindStart() => Nodes
            .Where(n => n.HasFlow && !Links.Any(l => l.To == n))
            .OrderByDescending(n => Links.Any(l => l.From == n))
            .ThenByDescending(n => n.IsSelected)
            .FirstOrDefault();

        private void ShowStep(int step)
        {
            if (_run == null) return;
            if (_run.Steps.Count == 0) { RefreshBar(); return; }   // only an error to show
            ClearMarks();
            _step = step;

            for (int i = 0; i <= step; i++)
            {
                var (node, text) = _run.Steps[i];
                bool failed = _run.Error.Length > 0 && i == _run.Steps.Count - 1;
                node.DebugState = failed ? DebugState.Error : i == step ? DebugState.Now : DebugState.Done;
                node.DebugText = text;

                // the wire that brought us to this node
                if (i > 0 && Links.FirstOrDefault(l => l.From == _run.Steps[i - 1].Node && l.To == node) is { } link)
                {
                    link.IsTaken = true;
                    _taken.Add(link);
                }
            }
            RefreshBar();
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
        }

        private void StopDebug()
        {
            ClearMarks();
            _run = null;
            _step = -1;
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