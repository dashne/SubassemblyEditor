using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>One path for layout mode (no targets yet), one for normal use. The preview runs Normal.</summary>
    public class LayoutModeNodeVm : SubassemblyNodeVm
    {
        public LayoutModeNodeVm() => Title = "Layout Mode LM1";

        public override bool HasNoOutput => true;
        public override string YesLabel => "Layout";
        public override string NoLabel => "Normal";
        public override string Summary => "Layout or Normal";

        public override Core.Node ToCore(string? next, string? nextNo) => new Core.LayoutModeNode
        {
            Id = Id,
            Layout = next,
            Normal = nextNo
        };

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline)
        {
            var layout = (Core.LayoutModeNode)made;
            if (layout is { Layout: null, Normal: null }) return "";
            return next == layout.Layout ? "Layout" : "Normal";
        }
    }
}