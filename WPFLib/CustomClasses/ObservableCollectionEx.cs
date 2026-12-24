using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using WPFLib.Interfaces;

namespace WPFLib.CustomClasses
{
    public sealed class ObservableCollectionEx<T> : ObservableCollection<T> where T : INotifyPropertyChanged
    {
        // this collection also reacts to changes in its components' properties

        public ObservableCollectionEx()
        {
            CollectionChanged += ObservableCollectionEx_CollectionChanged;
        }

        void ObservableCollectionEx_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e is { Action: NotifyCollectionChangedAction.Remove, OldItems: not null })
            {
                foreach (T item in e.OldItems)
                {
                    //Removed items
                    item.PropertyChanged -= EntityViewModelPropertyChanged;
                }
            }
            else if (e is { Action: NotifyCollectionChangedAction.Add, NewItems: not null })
            {
                foreach (T item in e.NewItems)
                {
                    //Added items
                    item.PropertyChanged += EntityViewModelPropertyChanged;
                }
            }
        }

        public void EntityViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            //This will get called when the property of an object inside the collection changes - note you must make it a 'reset' - dunno why
            NotifyCollectionChangedEventArgs args =
                new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
            OnCollectionChanged(args);
        }

        public void EntityViewModelPropertyChanged(object onCollectionExChanged)
        {
            throw new NotImplementedException();
        }
    }

    public sealed class ValidateObservableCollection<T> : ObservableCollection<T>, IValidateTrackingObject
        where T : INotifyPropertyChanged, IValidateTrackingObject
    {
        // this collection also reacts to changes in its components' properties

        public ValidateObservableCollection()
        {
            CollectionChanged += ObservableCollectionEx_CollectionChanged;
        }

        void ObservableCollectionEx_CollectionChanged(object? sender,
            NotifyCollectionChangedEventArgs e)
        {
            if (e is { Action: NotifyCollectionChangedAction.Remove, OldItems: not null })
            {
                foreach (T item in e.OldItems)
                {
                    //Removed items
                    item.PropertyChanged -= EntityViewModelPropertyChanged;
                }
            }
            else if (e is { Action: NotifyCollectionChangedAction.Add, NewItems: not null })
            {
                foreach (T item in e.NewItems)
                {
                    //Added items
                    item.PropertyChanged += EntityViewModelPropertyChanged;
                }
            }
        }

        public void EntityViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(IsValid))
            {
                //Debug.WriteLine("IIsValid: " + nameof(IsValid));
                OnPropertyChanged(new PropertyChangedEventArgs(nameof(IsValid)));
            }

            //This will get called when the property of an object inside the collection changes - note you must make it a 'reset' - dunno why
            NotifyCollectionChangedEventArgs args =
                new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
            OnCollectionChanged(args);
        }

        public void EntityViewModelPropertyChanged(object onCollectionExChanged)
        {
            throw new NotImplementedException();
        }

        public bool IsValid
        {
            get
            {
                var flag = this.All(t => t.IsValid);
                //Debug.WriteLine("get: " + nameof(IsValid));
                return flag;
            }
        }
    }
}