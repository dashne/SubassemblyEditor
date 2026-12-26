using Subassembly_Editor.Nodes.Vm;
using WPFLib.Common;

namespace Subassembly_Editor.Vm
{
    public partial class NodeEditorViewModel
    {
        private List<NodeVm> _path = [];
        private int _step = -1;

        private readonly List<LinkVm> _taken = [];

        public bool IsDebugging => _step >= 0;
        public string StepText => _step < 0 ? ""
            : $"Step {_step + 1} of {_path.Count} · {_path[_step].Title}";

        

        public RelayCommand StepNextCommand => new(() =>
        {
            if (_path.Count == 0) _path = BuildPath();
            ShowStep(Math.Min(_step + 1, _path.Count - 1));
        });

        public RelayCommand StepBackCommand => new(() => ShowStep(Math.Max(_step - 1, 0)));

        public RelayCommand StopDebugCommand => new(StopDebug);

        // the flow nodes in the order they run
        private List<NodeVm> BuildPath()
        {
            // a start node has a wire going out and none coming in; a selected one wins
            var node = Nodes.Where(n => Links.Any(l => l.From == n) && !Links.Any(l => l.To == n))
                .OrderByDescending(n => n.IsSelected)
                .FirstOrDefault();

            var path = new List<NodeVm>();
            while (node != null)
            {
                path.Add(node);
                // for now a Decision always takes the first (True) output
                node = Links.FirstOrDefault(l => l.From == node && !l.IsNo)?.To;
            }
            return path;
        }

        private void ShowStep(int step)
        {
            if (_path.Count == 0) return;
            _step = step;
            for (int i = 0; i < _path.Count; i++)
                _path[i].DebugState = i < step ? DebugState.Done
                    : i == step ? DebugState.Now
                    : DebugState.None;
            ClearTaken();
            for (int i = 0; i < step; i++)
            {
                var link = Links.First(l => l.From == _path[i] && l.To == _path[i + 1]);
                link.IsTaken = true;
                _taken.Add(link);
            }
            RefreshBar();
        }

        private void StopDebug()
        {
            foreach (var node in _path) node.DebugState = DebugState.None;
            _path = [];
            _step = -1;
            ClearTaken();
            RefreshBar();
        }
        private void ClearTaken()
        {
            foreach (var link in _taken) link.IsTaken = false;
            _taken.Clear();
        }
        private void RefreshBar()
        {
            OnPropertyChanged(nameof(IsDebugging));
            OnPropertyChanged(nameof(StepText));
        }
    }
}