namespace SEdit.Core;

public static partial class PktWriter
{
    // our condition -> the Visual Basic text that Civil 3D reads:
    //   "P1.X > 0 && Width != 3"  ->  "((P1.X > 0) AndAlso (Width <> 3))"
    private static string ConditionExpression(Graph graph, string text, List<string> issues, string nodeId)
    {
        text = text.Trim();
        while (InBrackets(text)) text = text[1..^1].Trim();

        // the weakest sign is cut first: || then &&
        foreach (var (sign, vb) in new[] { ("||", "OrElse"), ("&&", "AndAlso") })
            if (FindOutside(text, sign) is int at)
                return $"({ConditionExpression(graph, text[..at], issues, nodeId)} {vb} " +
                       $"{ConditionExpression(graph, text[(at + 2)..], issues, nodeId)})";

        // "<=" must be tried before "<"
        foreach (var (sign, vb) in new[] { ("<=", "<="), (">=", ">="), ("==", "="), ("!=", "<>"), ("<", "<"), (">", ">") })
            if (FindOutside(text, sign) is int at)
                return $"({Number(text[..at])} {vb} {Number(text[(at + sign.Length)..])})";

        if (text.StartsWith('!'))
            return $"(Not {ConditionExpression(graph, text[1..], issues, nodeId)})";
        // built-in True/False members are not compared with 0
        int dot = text.IndexOf('.');
        if (dot > 0 && IsTrueFalse(graph, text[..dot], text[(dot + 1)..]))
            return text;
        // only a number: anything but 0 means True
        return $"(({Number(text)}) <> 0)";

        string Number(string part) => ArgBody(graph, part.Trim(), issues, nodeId, "Condition");
    }

    // the ONE list of built-in True/False members
    private static bool IsTrueFalse(Graph graph, string owner, string member)
    {
        bool Same(string name) => string.Equals(name, owner, StringComparison.OrdinalIgnoreCase);

        return member.ToLowerInvariant() switch
        {
            "islayout" => Same("SA"),
            "isvalid" => graph.Targets.Any(Same)
                         || graph.Nodes.OfType<PointNode>().Any(p => Same(p.Id))
                         || graph.Nodes.OfType<LinkNode>().Any(l => Same(l.Id)),
            _ => BuiltInValues.IsTrueFalse($"{owner}.{member}") == true
        };
    }

    // where the sign is, ignoring everything inside brackets
    private static int? FindOutside(string text, string sign)
    {
        int depth = 0;
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == '(') depth++;
            else if (text[i] == ')') depth--;
            else if (depth == 0 && string.CompareOrdinal(text, i, sign, 0, sign.Length) == 0) return i;
        }
        return null;
    }

    // true for "(a && b)", false for "(a) && (b)"
    private static bool InBrackets(string text)
    {
        if (text.Length < 2 || text[0] != '(' || text[^1] != ')') return false;

        int depth = 0;
        for (int i = 0; i < text.Length - 1; i++)
        {
            if (text[i] == '(') depth++;
            else if (text[i] == ')') depth--;
            if (depth == 0) return false;   // the first bracket closed before the end
        }
        return true;
    }
}