using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    public class DecisionNodeVm : SubassemblyNodeVm
    {
        private string _condition = "P1.X > 0";

        public DecisionNodeVm()
        {
            Title = "Decision D1";
            ConditionPin = new(this, type: PinType.Boolean);
            ConditionPin.PropertyChanged += (_, _) => OnPropertyChanged(nameof(Summary));
        }

        public PinVm ConditionPin { get; }

        [Formula]
        public string Condition
        {
            get => _condition;
            set { SetProperty(ref _condition, value); OnPropertyChanged(nameof(Summary)); }
        }

        public override bool HasNoOutput => true;

        public override Core.Node ToCore(string? next, string? nextNo) => new Core.BranchNode
        {
            Id = Id,
            Condition = Value(ConditionPin, Condition),
            Then = next,
            Else = nextNo
        };
        public override string Summary => ConditionPin.IsConnected ? ConditionPin.Source : Condition;
    }
}