using System.Windows.Input;

namespace WPFLib.Common
{
    public class RelayCommand : ICommand
    {
        private readonly Action? _targetExecuteMethod;
        private readonly Func<bool>? _targetCanExecuteMethod;

        public RelayCommand(Action? targetCanExecuteMethod)
        {
            _targetExecuteMethod = targetCanExecuteMethod;
        }

        public RelayCommand(Action? targetExecuteMethod, Func<bool> targetCanExecuteMethod)
        {
            _targetExecuteMethod = targetExecuteMethod;
            _targetCanExecuteMethod = targetCanExecuteMethod;
        }

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        public bool CanExecute(object? parameter)
        {
            if (_targetCanExecuteMethod != null)
                return _targetCanExecuteMethod();
            return _targetExecuteMethod != null;
        }

        public void Execute(object? parameter)
        {
            _targetExecuteMethod?.Invoke();
        }

        public event EventHandler? CanExecuteChanged = delegate { };
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T>? _targetExecuteMethod;
        private readonly Func<T, bool>? _targetCanExecuteMethod;

        public RelayCommand(Action<T>? targetExecuteMethod)
        {
            _targetExecuteMethod = targetExecuteMethod;
        }

        public RelayCommand(Action<T> targetExecuteMethod, Func<T, bool> targetCanExecuteMethod)
        {
            _targetExecuteMethod = targetExecuteMethod;
            _targetCanExecuteMethod = targetCanExecuteMethod;
        }

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        #region implementation stuff

        public bool CanExecute(object? parameter)
        {
            if (_targetCanExecuteMethod != null && parameter is T param)
            {
                return _targetCanExecuteMethod(param);
            }
            return _targetExecuteMethod != null;
        }

        public void Execute(object? parameter)
        {
            if (parameter is T param)
            {
                _targetExecuteMethod?.Invoke(param);
            }
            
        }

        public event EventHandler? CanExecuteChanged = delegate { };

        #endregion
    }

}
