using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace Subassembly_Editor.Behaviors
{
    /// <summary>Ctrl+Z and Ctrl+Y work everywhere, also while the cursor is in a text box.</summary>
    public class UndoKeys : Behavior<Window>
    {
        public static readonly DependencyProperty UndoCommandProperty = DependencyProperty.Register(
            nameof(UndoCommand), typeof(ICommand), typeof(UndoKeys));
        public static readonly DependencyProperty RedoCommandProperty = DependencyProperty.Register(
            nameof(RedoCommand), typeof(ICommand), typeof(UndoKeys));

        public ICommand? UndoCommand
        {
            get => (ICommand?)GetValue(UndoCommandProperty);
            set => SetValue(UndoCommandProperty, value);
        }
        public ICommand? RedoCommand
        {
            get => (ICommand?)GetValue(RedoCommandProperty);
            set => SetValue(RedoCommandProperty, value);
        }

        // "Preview" = we get the key BEFORE the text box does its own undo
        protected override void OnAttached() => AssociatedObject.PreviewKeyDown += OnKeyDown;
        protected override void OnDetaching() => AssociatedObject.PreviewKeyDown -= OnKeyDown;

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers != ModifierKeys.Control) return;

            var command = e.Key switch { Key.Z => UndoCommand, Key.Y => RedoCommand, _ => null };
            if (command == null) return;

            // a box that saves only on Enter may hold text that is not saved yet: save it first
            if (Keyboard.FocusedElement is TextBox box
                && box.GetBindingExpression(TextBox.TextProperty) is BindingExpression { IsDirty: true } binding)
                binding.UpdateSource();

            command.Execute(null);
            e.Handled = true;
        }
    }
}