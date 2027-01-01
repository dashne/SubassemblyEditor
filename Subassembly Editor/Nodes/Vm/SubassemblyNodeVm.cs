using System.Globalization;
using Core = SEdit.Core;
using static System.FormattableString;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>Marks a drop-down that holds a target name, so renaming the target updates it.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class TargetNameAttribute : Attribute;

    /// <summary>Marks a drop-down that holds a parameter name, so renaming the parameter updates it.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ParameterNameAttribute : Attribute;

    /// <summary>A variable that a node creates.</summary>
    public sealed record VariableInfo(string Name, string Type);

    /// <summary>A node that knows about points, links and Core. The editor itself only knows NodeVm.</summary>
    public class SubassemblyNodeVm : NodeVm
    {

        public virtual string PointName => "";          // the point this node makes
        /// <summary>All the points it makes; a node with more than one overrides this.</summary>
        public virtual IReadOnlyList<string> PointNames => PointName.Length > 0 ? [PointName] : [];
        public virtual string LinkName => "";           // the name of its link
        /// <summary>All the links it makes; a node with more than one overrides this.</summary>
        public virtual IReadOnlyList<string> LinkNames => LinkName.Length > 0 ? [LinkName] : [];
        public virtual bool MakesLink => false;         // true when the link really exists
        public virtual bool HasStraightLinks => true;   // only straight links can be offset

        /// <summary>The variable this node creates (null: none).</summary>
        public virtual VariableInfo? Defines => null;

        /// <summary>The editor tells the node which variables exist before it, on every path.</summary>
        public virtual void ShowVariables(IReadOnlyList<VariableInfo> variables) { }

        /// <summary>The editor tells the node which Out parameters exist.</summary>
        public virtual void ShowOutputs(IReadOnlyList<string> names) { }

        /// <summary>The editor tells the node which points and links exist before it.</summary>
        public virtual void ShowEarlier(IReadOnlyList<string> points, IReadOnlyList<string> links) { }

        /// <summary>True when it has a link of any kind, auxiliary links too.</summary>
        public virtual bool HasAnyLink => LinkName.Length > 0;

        /// <summary>All links before this node, auxiliary links too.</summary>
        public virtual void ShowAllLinks(IReadOnlyList<string> links) { }

        /// <summary>Copied nodes got new names: use them ("P2" -> "P5").</summary>
        public virtual void Rename(IReadOnlyDictionary<string, string> points, IReadOnlyDictionary<string, string> links) { }

        /// <summary>The editor tells the node which targets exist.</summary>
        public virtual void ShowTargets(IReadOnlyList<string> offsets, IReadOnlyList<string> elevations,
                                        IReadOnlyList<string> surfaces)
        { }

        /// <summary>The rows this node adds to the debugger's values panel.</summary>
        public virtual IEnumerable<(string Name, string Text)> DebugPoints(string stepText, Core.Result result,
                                                                          Core.BaselineValues baseline) => [];

        /// <summary>This node for Core (run and export). null: it is not a flow node.</summary>
        public virtual Core.Node? ToCore(string? next, string? nextNo) => null;

        /// <summary>The same, for a node with its own outputs: "target" gives the node behind an output.</summary>
        public virtual Core.Node? ToCore(Func<int, string?> target) => ToCore(target(0), target(1));

        /// <summary>What the debugger shows for this node; "made" is what ToCore gave.</summary>
        public virtual string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) => "";

        // the editor fills these, so they are not saved
        protected override bool IsSaved(string property) =>
            base.IsSaved(property) && property is not ("HasLink" or "Points");

        // Civil 3D has no point named "Origin": for it, an empty field means the origin
        protected static string? NotOrigin(string point) =>
            point.Equals("Origin", StringComparison.OrdinalIgnoreCase) ? null : point;

        // "-2%" gives "-0.02"; in an expression "%" means remainder, so only a plain number is changed
        protected static string Percent(string text) =>
            text.Trim() is [.. var number, '%']
            && double.TryParse(number, CultureInfo.InvariantCulture, out double value)
                ? Invariant($"{value / 100}")
                : text;
    }
}