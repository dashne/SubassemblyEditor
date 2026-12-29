using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Windows;
using WPFLib.Common;
using Core = SEdit.Core;
using static System.FormattableString;

namespace Subassembly_Editor.Nodes.Vm
{
    public enum DebugState { None, Done, Now, Error, Next, Skipped }
    public class NodeVm : ViewModelBase
    {
        private string _title = "Node";

        private DebugState _debugState;
        public DebugState DebugState { get => _debugState; set => SetProperty(ref _debugState, value); }

        private string _debugText = "";
        public string DebugText { get => _debugText; set => SetProperty(ref _debugText, value); }

        private Point _location;
        private bool _isSelected;
        private bool _isExpanded = true;

        public string Title { get => _title; set => SetProperty(ref _title, value); }
        public Point Location
        {
            get => _location;
            set
            {
                SetProperty(ref _location, value);
                OnPropertyChanged(nameof(FlowInPoint));
                OnPropertyChanged(nameof(FlowOutPoint));
                OnPropertyChanged(nameof(FlowNoPoint));
            }
        }

        public virtual bool HasFlow => true;
        public virtual string OutputText => Title;
        /// <summary>One line shown when the node is collapsed.</summary>
        public virtual string Summary => "";
        public virtual string TextFor(PinVm pin) => OutputText;

        public Point FlowInPoint => new(Location.X + 1, Location.Y + 18.5);
        public Point FlowOutPoint => new(Location.X + 239, Location.Y + (HasNoOutput ? 48.5 : 18.5));
        public bool IsSelected { get => _isSelected; set => SetProperty(ref _isSelected, value); }
        public bool IsExpanded { get => _isExpanded; set => SetProperty(ref _isExpanded, value); }



        private bool _isFlowInConnected, _isFlowOutConnected;

        public bool IsFlowInConnected { get => _isFlowInConnected; set => SetProperty(ref _isFlowInConnected, value); }
        public bool IsFlowOutConnected { get => _isFlowOutConnected; set => SetProperty(ref _isFlowOutConnected, value); }

        public virtual bool HasNoOutput => false;   // only a Decision has a "No" output

        private bool _isFlowNoConnected;
        public bool IsFlowNoConnected { get => _isFlowNoConnected; set => SetProperty(ref _isFlowNoConnected, value); }


        public Point FlowNoPoint => new(Location.X + 239, Location.Y + 74.5);

        // ---- what each node type answers for itself (override only what you need) ----

        /// <summary>"Point P2" gives "P2".</summary>
        public string Id => Title[(Title.LastIndexOf(' ') + 1)..];

        public virtual string Warning => "";
        public bool HasWarning => Warning.Length > 0;

        public virtual string PointName => "";          // the point this node makes
        public virtual string LinkName => "";           // the name of its link
        public virtual bool MakesLink => false;         // true when the link really exists

        /// <summary>The editor tells the node which points and links exist before it.</summary>
        public virtual void ShowEarlier(IReadOnlyList<string> points, IReadOnlyList<string> links) { }

        /// <summary>Copied nodes got new names: use them ("P2" -> "P5").</summary>
        public virtual void Rename(IReadOnlyDictionary<string, string> points, IReadOnlyDictionary<string, string> links) { }

        /// <summary>This node for Core (run and export). null: it is not a flow node.</summary>
        public virtual Core.Node? ToCore(string? next, string? nextNo) => null;

        // a wired field gives the wired expression, otherwise the typed text
        protected static string Value(PinVm pin, string typed) => pin.IsConnected ? pin.Source : typed;

        // Civil 3D has no point named "Origin": for it, an empty field means the origin
        protected static string? NotOrigin(string point) =>
            point.Equals("Origin", StringComparison.OrdinalIgnoreCase) ? null : point;

        // "-2%" gives "-0.02"; in an expression "%" means remainder, so only a plain number is changed
        protected static string Percent(string text) =>
            text.Trim() is [.. var number, '%']
            && double.TryParse(number, CultureInfo.InvariantCulture, out double value)
                ? Invariant($"{value / 100}")
                : text;

        // the values that describe a node (for copy and save)
        public IEnumerable<PropertyInfo> SavedProperties() => GetType().GetProperties()
            .Where(p => p.SetMethod is { IsPublic: true } && p.Name is not ("IsSelected" or "IsFlowInConnected"
                or "IsFlowOutConnected" or "IsFlowNoConnected" or "HasLink" or "Points" or "DebugState" or "DebugText"));

        // a new node of the same type with the same values
        public NodeVm Clone()
        {
            var copy = (NodeVm)Activator.CreateInstance(GetType())!;
            foreach (var p in SavedProperties())
                p.SetValue(copy, p.GetValue(this));
            return copy;
        }

        /// <summary>All pins of this node, in the order they are declared.</summary>
        public IEnumerable<PinVm> Pins => PinProperties().Select(p => (PinVm)p.GetValue(this)!);

        private IEnumerable<PropertyInfo> PinProperties() =>
            GetType().GetProperties().Where(p => p.PropertyType == typeof(PinVm));

        public string PinName(PinVm pin) => PinProperties().First(p => Equals(p.GetValue(this), pin)).Name;

        public PinVm Pin(string name) => (PinVm)PinProperties().First(p => p.Name == name).GetValue(this)!;

        // my pin that matches a pin of the original node
        public PinVm SamePin(PinVm other) => Pin(other.Node.PinName(other));
    }
}