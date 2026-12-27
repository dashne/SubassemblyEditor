namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>Marks a text field that holds an expression, so it may use parameter names.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class FormulaAttribute : Attribute;

    /// <summary>Marks a field that holds codes ("Top,code1"), so it may name String parameters.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class CodeListAttribute : Attribute;
}