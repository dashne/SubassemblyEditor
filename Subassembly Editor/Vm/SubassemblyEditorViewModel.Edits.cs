using SEdit.Core;
using Subassembly_Editor.Nodes.Vm;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Subassembly_Editor.Vm
{
    // undo for Side, parameters and targets, and renaming them inside the nodes
    public partial class SubassemblyEditorViewModel
    {
        private List<FieldChange> _renamed = [];
        private SASide _side;
        private List<Parameter> _parameters = [];
        private List<TargetParameter> _targets = [];

        private void WatchEdits()
        {
            Side.PropertyChanged += (_, _) =>
            {
                var before = _side;
                var after = Side.Value;
                if (before == after) return;

                _side = after;
                if (!_replaying) _history.Add(redo: () => Side.Value = after, undo: () => Side.Value = before);
            };

            // a new name is written into the fields that use the old one
            Parameters.Renamed += (oldName, newName) => _renamed = RenameInNodes(oldName, newName);

            // add, delete, edit and move a row all come here
            Parameters.Changed += () =>
            {
                var before = _parameters;
                List<Parameter> after = [.. Parameters.Models];
                _parameters = after;

                var fields = _renamed;   // empty, unless this change is a rename
                _renamed = [];

                // the name and the fields are ONE undo step
                if (!_replaying && !before.SequenceEqual(after))
                    _history.Add(
                        redo: () => { LoadParameters(after); foreach (var f in fields) f.Field.SetValue(f.Node, f.New); },
                        undo: () => { LoadParameters(before); foreach (var f in fields) f.Field.SetValue(f.Node, f.Old); });
            };

            // the same for the Targets table
            TargetParameters.Renamed += (oldName, newName) => _renamed = RenameTargetInNodes(oldName, newName);

            TargetParameters.Changed += () =>
            {
                var before = _targets;
                List<TargetParameter> after = [.. TargetParameters.Models];
                _targets = after;

                var fields = _renamed;
                _renamed = [];

                if (!_replaying && _beforeDrag == null && !before.SequenceEqual(after))
                    _history.Add(
                        redo: () => { LoadTargets(after); foreach (var f in fields) f.Field.SetValue(f.Node, f.New); },
                        undo: () => { LoadTargets(before); foreach (var f in fields) f.Field.SetValue(f.Node, f.Old); });
            };
        }

        private List<FieldChange> RenameInNodes(string oldName, string newName)
        {
            string old = Regex.Escape(oldName);

            // in an expression: the old name as a whole word: not "Width2", not "P1.Width",
            // and not inside "quotes"
            var inFormula = new Regex($@"""[^""]*""|(?<![\w.]){old}(?![\w.(])", RegexOptions.IgnoreCase);

            // in a list of codes: a whole item between commas
            var inCodes = new Regex($@"(?<=(^|,)\s*){old}(?=\s*(,|$))", RegexOptions.IgnoreCase);

            // codes can only name a String parameter
            bool isText = Parameters.Models.Any(p => p.Name == newName && p.Type == ParamType.String);

            var changes = new List<FieldChange>();
            _system++;   // not typed by the user: no undo step of its own
            foreach (var node in Nodes)
                foreach (var field in node.GetType().GetProperties())
                {
                    // a drop-down holds the name alone
                    bool dropDown = field.IsDefined(typeof(ParameterNameAttribute));
                    var pattern = dropDown ? new Regex($"^{old}$")
                        : field.IsDefined(typeof(FormulaAttribute)) ? inFormula
                        : isText && field.IsDefined(typeof(CodeListAttribute)) ? inCodes
                        : null;
                    if (pattern == null) continue;

                    var before = (string)field.GetValue(node)!;
                    var after = pattern.Replace(before, m => m.Value.StartsWith('"') ? m.Value : newName);
                    if (after == before) continue;

                    field.SetValue(node, after);
                    changes.Add(new FieldChange(node, field, before, after));
                }
            _system--;
            return changes;
        }

        private void LoadParameters(List<Parameter> parameters)
        {
            _parameters = parameters;
            Parameters.Reset(parameters);
            RefreshTargets();   // the Out parameter lists
            GraphChanged();   // Reset is silent, so ask for a new preview
        }

        private void LoadTargets(List<TargetParameter> targets)
        {
            _targets = targets;
            TargetParameters.Reset(targets);
            RefreshTargets();   // the drop-down lists of the points
            GraphChanged();
        }

        protected override void ForgetEdits()
        {
            base.ForgetEdits();
            _side = Side.Value;
            _parameters = [.. Parameters.Models];
            _targets = [.. TargetParameters.Models];
        }
    }
}