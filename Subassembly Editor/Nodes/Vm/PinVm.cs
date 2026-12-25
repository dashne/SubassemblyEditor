using System;
using System.Collections.Generic;
using System.Text;
using WPFLib.Common;

namespace Subassembly_Editor.Nodes.Vm
{
    public class PinVm : ViewModelBase
    {
        private bool _isConnected;

        public bool IsConnected { get => _isConnected; set => SetProperty(ref _isConnected, value); }
    }
}
