using System;
using System.Collections.Generic;
using System.Text;
using WPFLib.Common;
using WPFLib.CustomClasses;

namespace Subassembly_Editor.Vm
{
    public class MainWindowViewModel : ViewModelBase
    {
        private AdvancedBindingList<NodeVm> _nodes;

        public AdvancedBindingList<NodeVm> Nodes
        {
            get => _nodes;
            set => SetProperty(ref _nodes, value);
        }    
               
        

        public MainWindowViewModel()
        {
            _nodes = [];

            Nodes.Add(new NodeVm() { X=60, Y=60 });
        }
    }
}
