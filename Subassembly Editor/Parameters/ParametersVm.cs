using SEdit.Core;
using System.Collections.ObjectModel;
using WPFLib.Common;

namespace Subassembly_Editor.Parameters
{
    /// <summary>Which row was dragged, and where it was dropped.</summary>
    public sealed record RowMove(object Item, int NewIndex);

    /// <summary>Your own parameters. All the rules come from Subassembly.Core (GraphEditor).</summary>
    public class ParametersVm : ViewModelBase
    {
        private Graph _graph = new() { Entry = "" };

        public ObservableCollection<ParameterVm> Items { get; } = [];

        /// <summary>Raised after any change.</summary>
        public event Action? Changed;

        /// <summary>Raised when a parameter got a new (accepted) name: old name, new name.</summary>
        public event Action<string, string>? Renamed;

        public IReadOnlyList<Parameter> Models => _graph.Parameters;

        /// <summary>Names a parameter may not take, because a target has them.</summary>
        public Func<IEnumerable<string>> TargetNames { get; set; } = () => [];

        private string _lastError = "";
        public string LastError { get => _lastError; set => SetProperty(ref _lastError, value); }

        public RelayCommand<RowMove> MoveCommand => new(Move);

        // the order here is the order Civil 3D shows
        private void Move(RowMove move)
        {
            if (MoveRow(move)) Changed?.Invoke();
        }

        // move without telling anyone; true if the order changed
        private bool MoveRow(RowMove move)
        {
            if (move.Item is not ParameterVm row) return false;
            int from = Items.IndexOf(row);
            int to = Math.Clamp(move.NewIndex, 0, Items.Count - 1);
            if (from < 0 || from == to) return false;

            var list = _graph.Parameters.ToList();
            var parameter = list[from];
            list.RemoveAt(from);
            list.Insert(to, parameter);
            _graph = _graph with { Parameters = list };

            Items.Move(from, to);
            return true;
        }

        public RelayCommand AddCommand => new(() =>
        {
            _graph = GraphEditor.AddParameter(_graph);   // Param1, Param2, ...
            Items.Add(new ParameterVm(this, _graph.Parameters[^1]));
            Changed?.Invoke();
        });

        // the last deletion (one row or many), so a mistake is easy to repair
        private List<(Parameter Parameter, int Index)> _deleted = [];
        public bool CanUndoDelete => _deleted.Count > 0;

        public void Remove(ParameterVm item) => RemoveRows([item]);

        // the Delete key: all selected rows
        public RelayCommand<IReadOnlyList<object>> DeleteRowsCommand => new(rows => RemoveRows([.. rows.OfType<ParameterVm>()]));

        private void RemoveRows(List<ParameterVm> rows)
        {
            // remember the places BEFORE anything is removed, top row first
            var doomed = rows.Where(Items.Contains).OrderBy(Items.IndexOf).ToList();
            if (doomed.Count == 0) return;
            _deleted = [.. doomed.Select(row => (row.Model, Items.IndexOf(row)))];

            foreach (var row in doomed)
            {
                _graph = GraphEditor.RemoveParameter(_graph, row.Model.Name);
                Items.Remove(row);
            }
            LastError = "";
            OnPropertyChanged(nameof(CanUndoDelete));
            Changed?.Invoke();
        }

        public RelayCommand UndoDeleteCommand => new(() =>
        {
            // if a name is used again meanwhile, restore nothing
            foreach (var (parameter, _) in _deleted)
                if (CheckName(parameter.Name, parameter) is { } problem) { LastError = problem; return; }

            foreach (var (parameter, index) in _deleted)
            {
                _graph = GraphEditor.AddParameter(_graph, parameter);   // goes to the end
                var row = new ParameterVm(this, parameter);
                Items.Add(row);
                MoveRow(new RowMove(row, index));                       // back to its place
            }
            Forget();
            Changed?.Invoke();
        });

        private void Forget()
        {
            _deleted = [];
            OnPropertyChanged(nameof(CanUndoDelete));
        }

        // returns "" when the change is accepted, otherwise the reason
        public string TryEdit(string name, Func<Parameter, Parameter> change, out Parameter? updated)
        {
            updated = null;
            var old = _graph.Parameters.FirstOrDefault(p => p.Name == name);
            if (old == null) return "";   // the designer sample

            var wanted = change(old);
            if (wanted == old) return "";
            if (wanted.Name != old.Name && CheckName(wanted.Name, old) is { } problem) return problem;

            try
            {
                _graph = GraphEditor.EditParameter(_graph, name, _ => wanted);
            }
            catch (ArgumentException ex)
            {
                return ex.Message;
            }
            updated = wanted;
            if (wanted.Name != old.Name) Renamed?.Invoke(old.Name, wanted.Name);   // BEFORE Changed
            Changed?.Invoke();
            return "";
        }

        // replace everything (load and new); throws if a parameter is not valid
        public void Reset(IEnumerable<Parameter> parameters)
        {
            var graph = new Graph { Entry = "" };
            foreach (var p in parameters) graph = GraphEditor.AddParameter(graph, p);

            _graph = graph;
            LastError = "";
            Forget();
            Items.Clear();
            foreach (var p in graph.Parameters) Items.Add(new ParameterVm(this, p));
        }

        // words that Civil 3D or C# already use
        private static readonly HashSet<string> Reserved = new(
            ("Side Geometry SubassemblyErrorCenter SubassemblyRunMode " +
             "abstract as base bool break byte case catch char checked class const continue decimal default delegate do double " +
             "else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface internal " +
             "is lock long namespace new null object operator out override params private protected public readonly ref return " +
             "sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked " +
             "unsafe ushort using virtual void volatile while").Split(' '), StringComparer.OrdinalIgnoreCase);

        private string? CheckName(string name, Parameter old)
        {
            if (Reserved.Contains(name)) return $"'{name}' is a reserved word";
            // expressions ignore upper and lower case, so two names must differ by more than that
            if (_graph.Parameters.Any(p => p != old && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
                return $"parameter '{name}' already exists";
            if (TargetNames().Contains(name, StringComparer.OrdinalIgnoreCase))
                return $"'{name}' is already a target";
            return null;
        }
    }
}