using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Xaml.Behaviors;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using TextBox = System.Windows.Controls.TextBox;

namespace WPFLib.Behaviors
{
    public class DataGridErrorCollection:Behavior<DataGrid>
    {
        public ObservableCollection<string> ExcludingChars
        {
            get => (ObservableCollection<string>)GetValue(ExcludingCharsProperty);
            set => SetValue(ExcludingCharsProperty, value);
        }

        public static readonly DependencyProperty ExcludingCharsProperty =
            DependencyProperty.Register(nameof(ExcludingChars), typeof(ObservableCollection<string>), typeof(DataGridErrorCollection),
                new PropertyMetadata(new ObservableCollection<string>()));
        public ObservableCollection<string>? Errors
        {
            get => (ObservableCollection<string>) GetValue(ErrorsProperty);
            set => SetValue(ErrorsProperty, value);
        }

        public static readonly DependencyProperty ErrorsProperty =
            DependencyProperty.Register(nameof(Errors), typeof(ObservableCollection<string>), typeof(DataGridErrorCollection),
                new PropertyMetadata(new ObservableCollection<string>()));

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.KeyUp += OnKeyUp;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.KeyUp += OnKeyUp;
        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            if (Errors == null) return;
            Errors.Clear();
            if (!(sender is DataGrid dg)) return;
            foreach (var r in dg.Items)
            {
                for (int i = 0; i < dg.Columns.Count; i++) // index of column necessary for binding expression
                {
                    var cc = dg.Columns[i].GetCellContent(r);
                    var list = cc?.BindingGroup.BindingExpressions.Where(b=>b.ValidationError?.ErrorContent != null).ToList();
                    if (list == null) continue;
                        foreach (var be in list)
                        {
                            if (be?.ValidationError?.ErrorContent == null) continue;
                            if (!(be.Target is TextBox tb)) continue;
                            var be2 = tb.GetBindingExpression(TextBox.TextProperty);
                            if (be2 == null) continue;
                            var error = be.ValidationError.ErrorContent + " Of " + be2.ParentBinding.Path.Path;
                            Errors.Add(error);
                        }

                    break;
                }
            }
        }
    }
}
