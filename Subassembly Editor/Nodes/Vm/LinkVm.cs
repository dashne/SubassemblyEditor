using System;
using System.Collections.Generic;
using System.Text;

namespace Subassembly_Editor.Nodes.Vm
{
    public class LinkVm(NodeVm from, NodeVm to)
    {
        public NodeVm From { get; } = from;
        public NodeVm To { get; } = to;
    }
}
