using System.Collections.ObjectModel;
using System.ComponentModel;

namespace WPFLib.CustomClasses
{
    public class AdvancedBindingList<T> : BindingList<T>
    {
        public ObservableCollection<T> FilterSource { get; set; }
        public AdvancedBindingList()
        {
            FilterSource = new ObservableCollection<T>();
            this.ListChanged += OnListChanged;
        }

        public void AddRange(IEnumerable<T>? source)
        {
            if(source == null) return;
            foreach (var t in source)
            {
                Add(t);
            }
        }

        private void OnListChanged(object? sender, ListChangedEventArgs e)
        {
            switch (e.ListChangedType)
            {
                case ListChangedType.Reset:
                {
                    FilterSource.Clear();
                    foreach (var t in this)
                    {
                        FilterSource.Add(t);
                    }
                }
                    break;
                case ListChangedType.ItemAdded:
                    FilterSource.Add(this[e.NewIndex]);
                    break;
                case ListChangedType.ItemDeleted:
                    FilterSource.Remove(FilterSource[e.NewIndex]);
                    break;
                case ListChangedType.ItemMoved:
                {
                    throw new NotSupportedException("Moving Item not Supported");
                }
                case ListChangedType.ItemChanged:
                    break;
                case ListChangedType.PropertyDescriptorAdded:
                    break;
                case ListChangedType.PropertyDescriptorDeleted:
                    break;
                case ListChangedType.PropertyDescriptorChanged:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            //base.OnListChanged(e);
        }
    }
}
