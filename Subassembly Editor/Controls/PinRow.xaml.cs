using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Subassembly_Editor.Nodes.Vm;

namespace Subassembly_Editor.Controls
{
    /// <summary>
    /// Interaction logic for PinRow.xaml
    /// </summary>
    public partial class PinRow : UserControl
    {
        public static readonly DependencyProperty PinProperty =
            DependencyProperty.Register(nameof(Pin), typeof(PinVm), typeof(PinRow));
        public PinVm? Pin { get => (PinVm?)GetValue(PinProperty); set => SetValue(PinProperty, value); }

        public static readonly DependencyProperty IsConnectedProperty =
            DependencyProperty.Register(nameof(IsConnected), typeof(bool), typeof(PinRow),
                new PropertyMetadata(false));

        public bool IsConnected
        {
            get => (bool)GetValue(IsConnectedProperty);
            set => SetValue(IsConnectedProperty, value);
        }
        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register(nameof(Label), typeof(string), typeof(PinRow),
                new PropertyMetadata("Label"));

        public static readonly DependencyProperty PinVisibilityProperty =
            DependencyProperty.Register(nameof(PinVisibility), typeof(Visibility), typeof(PinRow),
                new PropertyMetadata(Visibility.Visible));

        public string Label
        {
            get => (string)GetValue(LabelProperty);
            set => SetValue(LabelProperty, value);
        }

        public Visibility PinVisibility
        {
            get => (Visibility)GetValue(PinVisibilityProperty);
            set => SetValue(PinVisibilityProperty, value);
        }

        public PinRow() => InitializeComponent();
    }
}
