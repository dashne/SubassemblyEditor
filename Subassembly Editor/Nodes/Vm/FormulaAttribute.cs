namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>Marks a text field that holds an expression, so it may use parameter names.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class FormulaAttribute : Attribute;
}