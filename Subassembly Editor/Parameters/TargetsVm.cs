using SEdit.Core;
using System.Collections.ObjectModel;
using System.Globalization;
using WPFLib.Common;

namespace Subassembly_Editor.Parameters
{
    /// <summary>The target parameters. takenNames = names of the normal parameters.</summary>
    public class TargetsVm(Func<IEnumerable<string>> takenNames) : ViewModelBase
    {
        private Graph _graph = new() { Entry = "" };
        private string _lastError = "";

        public static IReadOnlyCollection<TargetVm> Samples { get; } =
        [
            new TargetVm(new (() => []), new TargetParameter("offset", TargetParameterType.Offset, 0)),
            new TargetVm(new (() => []), new TargetParameter("elevation", TargetParameterType.Elevation, 0)),
            new TargetVm(new (() => []), new TargetParameter("surface", TargetParameterType.Surface, 0))
        ];

        public ObservableCollection<TargetVm> Items { get; } = [];
        public IReadOnlyList<TargetParameter> Models => _graph.TargetParameters;
        public string LastError { get => _lastError; set => SetProperty(ref _lastError, value); }
        public event Action? Changed;
        public event Action<string, string>? Renamed;   // old name, new name

        public RelayCommand AddCommand => new(() =>
        {
            // a normal parameter may already be called "Target"
            var probe = _graph with { Parameters = takenNames().Select(n => new Parameter(n, 0)).ToList() };
            _graph = GraphEditor.AddTarget(_graph, GraphEditor.NewTargetName(probe));
            Items.Add(new TargetVm(this, _graph.TargetParameters[^1]));
            Changed?.Invoke();
        });

        public RelayCommand<RowMove> MoveCommand => new(move =>
        {
            if (MoveRow(move)) Changed?.Invoke();
        });

        // move without telling anyone; true if the order changed
        private bool MoveRow(RowMove move)
        {
            if (move.Item is not TargetVm row) return false;
            int from = Items.IndexOf(row);
            int to = Math.Clamp(move.NewIndex, 0, Items.Count - 1);
            if (from < 0 || from == to) return false;

            var list = _graph.TargetParameters.ToList();
            var target = list[from];
            list.RemoveAt(from);
            list.Insert(to, target);
            _graph = _graph with { TargetParameters = list, Targets = list.Select(t => t.Name).ToList() };

            Items.Move(from, to);
            return true;
        }

        // the last deletion (one row or many)
        private List<(TargetParameter Target, int Index)> _deleted = [];
        public bool CanUndoDelete => _deleted.Count > 0;

        public void Remove(TargetVm item) => RemoveRows([item]);

        
        // the Delete key: all selected rows
        public RelayCommand<IReadOnlyList<object>> DeleteRowsCommand => new(rows => RemoveRows([.. rows.OfType<TargetVm>()]));

        private void RemoveRows(List<TargetVm> rows)
        {
            // remember the places BEFORE anything is removed, top row first
            var doomed = rows.Where(Items.Contains).OrderBy(Items.IndexOf).ToList();
            if (doomed.Count == 0) return;
            _deleted = [.. doomed.Select(row => (row.Model, Items.IndexOf(row)))];

            foreach (var row in doomed)
            {
                _graph = GraphEditor.RemoveTarget(_graph, row.Model.Name);
                Items.Remove(row);
            }
            LastError = "";
            OnPropertyChanged(nameof(CanUndoDelete));
            Changed?.Invoke();
        }

        public RelayCommand UndoDeleteCommand => new(() =>
        {
            // if a name is used again meanwhile, restore nothing
            foreach (var (target, _) in _deleted)
                if (IsTaken(target.Name) || Items.Any(i => string.Equals(i.Name, target.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    LastError = $"'{target.Name}' is already used";
                    return;
                }

            foreach (var (target, index) in _deleted)
            {
                _graph = GraphEditor.EditTarget(GraphEditor.AddTarget(_graph, target.Name), target.Name, _ => target);
                var row = new TargetVm(this, target);
                Items.Add(row);
                MoveRow(new RowMove(row, index));   // back to its place
            }
            LastError = "";
            Forget();
            Changed?.Invoke();
        });

        private void Forget()
        {
            _deleted = [];
            OnPropertyChanged(nameof(CanUndoDelete));
        }

        private bool IsTaken(string name) => takenNames().Contains(name, StringComparer.OrdinalIgnoreCase);

        // the new model, or the old one if the change is refused
        public TargetParameter Edit(TargetParameter old, Func<TargetParameter, TargetParameter> change)
        {
            var wanted = change(old);
            if (wanted == old) return old;
            if (IsTaken(wanted.Name))
            {
                LastError = $"'{wanted.Name}' is already a parameter";
                return old;
            }
            try
            {
                _graph = GraphEditor.EditTarget(_graph, old.Name, _ => wanted);
            }
            catch (ArgumentException ex)
            {
                LastError = ex.Message;
                return old;
            }
            LastError = "";
            if (wanted.Name != old.Name) Renamed?.Invoke(old.Name, wanted.Name);
            Changed?.Invoke();
            return _graph.TargetParameters.First(t => t.Name == wanted.Name);
        }

        // replace everything (load and new)
        public void Reset(IEnumerable<TargetParameter> targets)
        {
            var graph = new Graph { Entry = "" };
            foreach (var target in targets)
                graph = GraphEditor.EditTarget(GraphEditor.AddTarget(graph, target.Name), target.Name, _ => target);

            _graph = graph;
            LastError = "";
            Forget();
            Items.Clear();
            foreach (var target in graph.TargetParameters) Items.Add(new TargetVm(this, target));
        }
    }

    /// <summary>One row of the target table.</summary>
    public class TargetVm(TargetsVm owner, TargetParameter model) : ViewModelBase
    {
        public TargetParameter Model { get; private set; } = model;
        // ONE list, always the same object: a new list each time makes the ComboBox
        // select again, which calls Type again, without end (stack overflow)
        public IReadOnlyList<TargetParameterType> Types { get; } = Enum.GetValues<TargetParameterType>();

        public string Name { get => Model.Name; set => Change(t => t with { Name = value.Trim() }); }
        public TargetParameterType Type { get => Model.Type; set { if (value != Model.Type) Change(t => t with { Type = value }); } }
        public bool IsEnabled { get => Model.IsEnabled; set => Change(t => t with { IsEnabled = value }); }

        // empty, or the same as the name, means "use the name"
        public string DisplayName
        {
            get => Model.DisplayName ?? Model.Name;
            set => Change(t => t with { DisplayName = value.Trim() is var v && (v.Length == 0 || v == t.Name) ? null : v });
        }

        public string ValueText
        {
            get => Model.Value.ToString(CultureInfo.InvariantCulture);
            set
            {
                if (double.TryParse(value, CultureInfo.InvariantCulture, out double number))
                    Change(t => GraphEditor.SetTargetValue(t, number));
                else OnPropertyChanged(nameof(ValueText));
            }
        }

        public void SetVertices(List<SurfaceVertex>? vertices) => Change(t => t with { SurfaceVertices = vertices });

        public RelayCommand DeleteCommand => new(() => owner.Remove(this));

        private void Change(Func<TargetParameter, TargetParameter> change)
        {
            Model = owner.Edit(Model, change);
            OnPropertyChanged("");   // shows the old value again if it was refused
        }
    }
}