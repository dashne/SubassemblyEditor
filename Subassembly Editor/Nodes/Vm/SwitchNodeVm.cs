using System.Collections.ObjectModel;
using WPFLib.Common;
using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>One case of a Switch. The id stays with its wire when other cases are removed.</summary>
    public sealed record SwitchCase(int Id, string Value);

    /// <summary>The flow takes the output whose value equals the expression, otherwise "Default".</summary>
    public class SwitchNodeVm : SubassemblyNodeVm
    {
        private string _expression = "";
        private SwitchCase[] _cases = [new(1, "1"), new(2, "2")];

        public SwitchNodeVm()
        {
            Title = "Switch SW1";
            ExpressionPin = new(this, type: PinTypes.Message);   // text, number or True/False
            ExpressionPin.PropertyChanged += (_, _) => OnPropertyChanged(nameof(Summary));
            ShowRows();
        }

        public PinVm ExpressionPin { get; }

        [Formula]
        public string Expression
        {
            get => _expression;
            set
            {
                SetProperty(ref _expression, value);
                OnPropertyChanged(nameof(Summary));
                OnPropertyChanged(nameof(Warning));
                OnPropertyChanged(nameof(HasWarning));
            }
        }

        // saved, copied and undone as one value, so it is always replaced, never changed
        public SwitchCase[] Cases
        {
            get => _cases;
            set
            {
                SetProperty(ref _cases, value);
                ShowRows();
                RefreshOutputs();
                OnPropertyChanged(nameof(Warning));
                OnPropertyChanged(nameof(HasWarning));
            }
        }

        /// <summary>The rows of the view.</summary>
        public ObservableCollection<SwitchCaseRow> Rows { get; } = [];

        private void ShowRows()
        {
            if (Rows.Select(r => r.Id).SequenceEqual(Cases.Select(c => c.Id)))
            {
                foreach (var row in Rows) row.Refresh();   // keep the text boxes while you type
                return;
            }
            Rows.Clear();
            foreach (var item in Cases) Rows.Add(new SwitchCaseRow(this, item.Id));
        }

        public RelayCommand AddCaseCommand => new(() =>
        {
            int number = 1;
            while (Cases.Any(c => c.Value == number.ToString())) number++;
            Cases = [.. Cases, new(Cases.Select(c => c.Id).DefaultIfEmpty().Max() + 1, number.ToString())];
        });

        internal string ValueOf(int id) => Cases.FirstOrDefault(c => c.Id == id)?.Value ?? "";
        internal void Remove(int id) => Cases = [.. Cases.Where(c => c.Id != id)];
        internal void SetValue(int id, string value)
        {
            if (value != ValueOf(id)) Cases = [.. Cases.Select(c => c.Id == id ? c with { Value = value } : c)];
        }

        // output 0 is "Default", the last row
        public override bool HasNoOutput => true;
        public override IReadOnlyList<int> OutputIds => [.. Cases.Select(c => c.Id), 0];
        public override string OutputName(int output) => output == 0 ? "Default" : ValueOf(output);
        public override string OutputColor(int output) => output == 0 ? "#9AA3B2" : "#6EE787";

        public override Core.Node ToCore(Func<int, string?> target) => new Core.SwitchNode
        {
            Id = Id,
            Expression = Value(ExpressionPin, Expression),
            Cases = [.. Cases.Select(c => new Core.SwitchBranch(c.Value.Trim(), target(c.Id)))],
            Default = target(0)
        };

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            !result.SwitchChoices.TryGetValue(made.Id, out int chosen) ? ""
            : chosen < 0 ? "Default" : $"Case {((Core.SwitchNode)made).Cases[chosen].Value}";

        /// <summary>The output that a step with this text took.</summary>
        public int OutputOf(string stepText) =>
            Cases.FirstOrDefault(c => "Case " + c.Value.Trim() == stepText)?.Id ?? 0;

        public override string Summary => ExpressionPin.IsConnected ? ExpressionPin.Source : Expression;

        public override string Warning =>
            Summary.Trim().Length == 0 ? "Type an expression"
            : Cases.Length == 0 ? "Add a case"
            : Cases.Any(c => c.Value.Trim().Length == 0) ? "A case has no value"
            : Cases.GroupBy(c => c.Value.Trim()).Any(g => g.Count() > 1) ? "Two cases have the same value"
            : "";
    }

    public class SwitchCaseRow(SwitchNodeVm node, int id) : ViewModelBase
    {
        public int Id { get; } = id;
        public string Value { get => node.ValueOf(Id); set => node.SetValue(Id, value); }
        public RelayCommand RemoveCommand => new(() => node.Remove(Id));
        public void Refresh() => OnPropertyChanged(nameof(Value));
    }
}