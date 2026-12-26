using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Subassembly_Editor.Behaviors
{
    /// <summary>The Delete key removes the selected rows of a DataGrid.</summary>
    public class RowDelete : Behavior<DataGrid>
    {
        public static readonly DependencyProperty DeleteCommandProperty = DependencyProperty.Register(
            nameof(DeleteCommand), typeof(ICommand), typeof(RowDelete));

        public ICommand? DeleteCommand
        {
            get => (ICommand?)GetValue(DeleteCommandProperty);
            set => SetValue(DeleteCommandProperty, value);
        }

        protected override void OnAttached() => AssociatedObject.PreviewKeyDown += OnKeyDown;
        protected override void OnDetaching() => AssociatedObject.PreviewKeyDown -= OnKeyDown;

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            // in a text box, Delete removes characters, not rows
            if (e.Key != Key.Delete || e.OriginalSource is TextBox) return;

            IReadOnlyList<object> rows = [.. AssociatedObject.SelectedItems.Cast<object>()];
            DeleteCommand?.Execute(rows);
            e.Handled = true;
        }
    }
}