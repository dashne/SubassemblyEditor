using System.Collections;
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

        public RelayCommand AddCommand => new(() =>
        {
            // a normal parameter may already be called "Target"
            var probe = _graph with { Parameters = takenNames().Select(n => new Parameter(n, 0)).ToList() };
            _graph = GraphEditor.AddTarget(_graph, GraphEditor.NewTargetName(probe));
            Items.Add(new TargetVm(this, _graph.TargetParameters[^1]));
            Changed?.Invoke();
        });

        public void Remove(TargetVm item)
        {
            _graph = GraphEditor.RemoveTarget(_graph, item.Model.Name);
            Items.Remove(item);
            LastError = "";
            Changed?.Invoke();
        }

        // the new model, or the old one if the change is refused
        public TargetParameter Edit(TargetParameter old, Func<TargetParameter, TargetParameter> change)
        {
            var wanted = change(old);
            if (wanted == old) return old;
            if (takenNames().Contains(wanted.Name, StringComparer.OrdinalIgnoreCase))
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
            Items.Clear();
            foreach (var target in graph.TargetParameters) Items.Add(new TargetVm(this, target));
        }
    }

    /// <summary>One row of the target table.</summary>
    public class TargetVm(TargetsVm owner, TargetParameter model) : ViewModelBase
    {
        public TargetParameter Model { get; private set; } = model;
        public IReadOnlyList<TargetParameterType> Types => Enum.GetValues<TargetParameterType>();

        public string Name { get => Model.Name; set => Change(t => t with { Name = value.Trim() }); }
        public TargetParameterType Type { get => Model.Type; set => Change(t => t with { Type = value }); }
        public bool IsEnabled { get => Model.IsEnabled; set => Change(t => t with { IsEnabled = value }); }

        public string? DisplayName { get => Model.DisplayName; set => Change(t => t with { DisplayName = value }); }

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

        public RelayCommand DeleteCommand => new(() => owner.Remove(this));

        private void Change(Func<TargetParameter, TargetParameter> change)
        {
            Model = owner.Edit(Model, change);
            OnPropertyChanged("");   // shows the old value again if it was refused
        }
    }
}