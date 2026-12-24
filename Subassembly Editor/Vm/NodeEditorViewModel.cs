using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;
using WPFLib.Common;
using WPFLib.CustomClasses;

namespace Subassembly_Editor.Vm
{
    public class NodeEditorViewModel : ViewModelBase
    {
        private Matrix _viewMatrix;

        public Matrix ViewMatrix
        {
            get => _viewMatrix;
            set => SetProperty(ref _viewMatrix, value);
        }

        private AdvancedBindingList<NodeVm> _nodes;

        public AdvancedBindingList<NodeVm> Nodes
        {
            get => _nodes;
            set => SetProperty(ref _nodes, value);
        }

        public NodeEditorViewModel()
        {
            _nodes = [];
        }
    }
}
