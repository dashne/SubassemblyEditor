using System.Globalization;
using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>Gives a value to an Out parameter.</summary>
    public class OutputNodeVm : SubassemblyNodeVm
    {
        private string _parameter = "", _value = "0";
        private IReadOnlyList<string> _outputs = [];

        public OutputNodeVm()
        {
            Title = "Set Output O1";
            ValuePin = new(this);
            ValuePin.PropertyChanged += (_, _) => OnPropertyChanged(nameof(Summary));
        }

        public PinVm ValuePin { get; }

        /// <summary>The Out parameters that take a number.</summary>
        public IReadOnlyList<string> Outputs => _outputs;

        [ParameterName]
        public string Parameter
        {
            get => _parameter;
            set
            {
                if (value is null || value == _parameter) return;
                SetProperty(ref _parameter, value);
                Refresh();
            }
        }

        [Formula]
        public string Value
        {
            get => _value;
            set
            {
                if (value is null || value == _value) return;
                SetProperty(ref _value, value);
                Refresh();
            }
        }

        public override void ShowOutputs(IReadOnlyList<string> names)
        {
            if (_outputs.SequenceEqual(names)) return;
            _outputs = [.. names];
            OnPropertyChanged(nameof(Outputs));
            OnPropertyChanged(nameof(Parameter));
            Refresh();
        }

        private void Refresh()
        {
            OnPropertyChanged(nameof(Summary));
            OnPropertyChanged(nameof(Warning));
            OnPropertyChanged(nameof(HasWarning));
        }

        public override string Summary => $"{Parameter} = {(ValuePin.IsConnected ? ValuePin.Source : Value)}";

        public override string Warning =>
            _outputs.Count == 0 ? "Add an Out parameter (Double, Integer or Grade) in the parameters table"
            : Parameter.Length == 0 ? "Choose an Out parameter"
            : _outputs.Contains(Parameter) ? ""
            : $"Not an Out parameter: {Parameter}";

        public override Core.Node ToCore(string? next, string? nextNo) => new Core.OutputNode
        {
            Id = Id,
            Next = next,
            Parameter = Parameter,
            Value = Percent(Value(ValuePin, Value))
        };

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            result.Outputs.TryGetValue(Parameter, out double number)
                ? $"{Parameter} = {number.ToString("0.###", CultureInfo.InvariantCulture)}"
                : Summary;
    }
}