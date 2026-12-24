using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Xaml.Behaviors;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using TextBox = System.Windows.Controls.TextBox;

namespace WPFLib.Behaviors
{
    public class ValidationErrorTextColumn : Behavior<DataGrid>
    {
        public ValidationError? ValidationError
        {
            get => (ValidationError)GetValue(ValidationErrorProperty);
            set => SetValue(ValidationErrorProperty, value);
        }

        public static readonly DependencyProperty ValidationErrorProperty =
            DependencyProperty.Register("ValidationError", typeof(ValidationError),
                typeof(ValidationErrorTextColumn), new PropertyMetadata(null));


        public string PropertyName
        {
            get => (string)GetValue(PropertyNameProperty);
            set => SetValue(PropertyNameProperty, value);
        }

        public static readonly DependencyProperty PropertyNameProperty =
            DependencyProperty.Register("PropertyName", typeof(string),
                typeof(ValidationErrorTextColumn), new PropertyMetadata(null));

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.KeyUp += OnKeyUp;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.KeyUp -= OnKeyUp;
        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            ValidationError = null; // its needed
            var tb = (DataGrid) sender;
            foreach (var column in tb.Columns)
            {
                foreach (var t1 in tb.Items)
                {
                    if (t1 == null) continue;
                    if (!(column.GetCellContent(t1) is TextBox c)) continue;
                    var be = c.GetBindingExpression(TextBox.TextProperty);
                    if (be == null) continue;
                    ValidationError = be.ValidationError;
                    PropertyName = be.ParentBinding.Path.Path;
                    //DataGridErrorAction?.Invoke();
                }
            }
        }
    }
    
    // for datagrid text grid column or datagrid  template->textbox data template 
    public class ValidationErrorStringTextColumn : Behavior<DataGrid>
    {
        public string? Error
        {
            get => (string?)GetValue(ErrorListProperty);
            set => SetValue(ErrorListProperty, value);
        }

        public static readonly DependencyProperty ErrorListProperty =
            DependencyProperty.Register("Error", typeof(string),
                typeof(ValidationErrorStringTextColumn), new PropertyMetadata(null));


        protected override void OnAttached()
        {
            base.OnAttached();
            //AssociatedObject.KeyUp += OnKeyUp;
            AssociatedObject.CurrentCellChanged += OnCurrentCellChanged;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            //AssociatedObject.KeyUp -= OnKeyUp;
            AssociatedObject.CurrentCellChanged -= OnCurrentCellChanged;
        }

        private void OnCurrentCellChanged(object? sender, EventArgs e)
        {
            Debug.WriteLine("====== inside KeyUp");
            Error = null; // its needed
            if (sender is not DataGrid tb) return;
            foreach (var column in tb.Columns)
            {
                Debug.WriteLine("====== inside columns");
                foreach (var t1 in tb.Items)
                {
                    Debug.WriteLine("====== inside items");
                    if (t1 == null) continue;
                    var nn = column.GetCellContent(t1);
                    TextBox? c;
                    if (column.GetCellContent(t1) is TextBox ttb)
                        c = ttb;
                    else c = FindChild<TextBox>(nn);
                    
                    if (c == null) continue;
                    Debug.WriteLine("----------------TextBox is not null -----------------------------");
                    var be = c.GetBindingExpression(TextBox.TextProperty);
                    if (be == null) continue;
                    var ve = be.ValidationError;
                    var n = be.ParentBinding.Path.Path;
                    if (ve == null || n == null || ve.ErrorContent == null) continue;
                    var splitted = n.Split('.');
                    Error = ve.ErrorContent + " of " + splitted[splitted.Length - 1] + "\n";
                }
            }
        }

        private T? FindChild<T>(DependencyObject? nn) where T : DependencyObject
        {
            if(nn == null) return null;
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(nn); i++)
            {
                var child = VisualTreeHelper.GetChild(nn, i);
                if (child is T dependencyObject) return dependencyObject;
                else
                {
                    var childOfChild = FindChild<T>(child);
                    if (childOfChild != null) return childOfChild;
                }
            }
            return null;
        }
    }

    // for single Textbox inside datagrid column
    public class ValidationErrorStringTextBox : Behavior<TextBox>
    {
        public Dictionary<string, string?> Error
        {
            get => (Dictionary<string, string?>)GetValue(ErrorProperty);
            set => SetValue(ErrorProperty, value);
        }

        public static readonly DependencyProperty ErrorProperty =
            DependencyProperty.Register("Error", typeof(Dictionary<string, string>),
                typeof(ValidationErrorStringTextBox), new PropertyMetadata(null));


        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.LostFocus += OnCurrentCellChanged;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.LostFocus -= OnCurrentCellChanged;
        }

        private void OnCurrentCellChanged(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            var be = tb.GetBindingExpression(TextBox.TextProperty);
            if (be == null) return;
            var ve = be.ValidationError;
            var n = be.ParentBinding.Path.Path;
            if (ve != null && n != null && ve.ErrorContent != null)
            {
                if (Error.TryGetValue(n, out _))//  Error.ContainsKey(n))
                    Error[n] = ve.ErrorContent as string;
                else
                {
                    Error.Add(n, ve.ErrorContent as string);
                }
            }
            else if (n != null)
            {
                Error.Remove(n);
            }

        }
    }

}
