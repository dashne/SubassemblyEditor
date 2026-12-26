using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Subassembly_Editor.Behaviors
{
    /// <summary>Enter saves what you typed in a TextBox (without it, only leaving the box does).</summary>
    public static class CommitOnEnter
    {
        public static readonly DependencyProperty IsOnProperty = DependencyProperty.RegisterAttached(
            "IsOn", typeof(bool), typeof(CommitOnEnter), new PropertyMetadata(false, OnChanged));

        public static void SetIsOn(DependencyObject box, bool value) => box.SetValue(IsOnProperty, value);
        public static bool GetIsOn(DependencyObject box) => (bool)box.GetValue(IsOnProperty);

        private static void OnChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
        {
            if (target is not TextBox box) return;
            box.KeyDown -= OnKeyDown;
            if ((bool)e.NewValue) box.KeyDown += OnKeyDown;
        }

        private static void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            ((TextBox)sender).GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        }
    }
}