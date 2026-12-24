using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Subassembly_Editor.Controls
{
    public class NodeItemsControl:ItemsControl
    {
        protected override DependencyObject GetContainerForItemOverride() => new NodeContainer();

        protected override bool IsItemItsOwnContainerOverride(object item) => item is NodeContainer;

    }
}
