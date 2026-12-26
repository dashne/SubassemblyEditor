using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Windows;
using WPFLib.Common;

namespace Subassembly_Editor.Nodes.Vm
{
    public class NodeVm : ViewModelBase
    {
        private string _title = "Node";

        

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
    }
}
