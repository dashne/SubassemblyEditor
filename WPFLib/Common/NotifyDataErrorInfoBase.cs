using System.Collections;
using System.ComponentModel;
using System.Text;
using System.Windows.Controls;

namespace WPFLib.Common
{
    public class NotifyDataErrorInfoBase : Observable, INotifyDataErrorInfo
    {
        protected readonly Dictionary<string, List<string>> Errors;
        protected readonly Dictionary<string, ValidationError?> ValidationErrors;
        protected NotifyDataErrorInfoBase()
        {
            Errors = new Dictionary<string, List<string>>();
            ValidationErrors = new Dictionary<string, ValidationError?>();
        }

        public bool HasErrors => Errors.Any();
        public bool HasValidationError => ValidationErrors.Any(r => r.Value != null);

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public IEnumerable GetErrors(string? propertyName)
        {
            return propertyName != null && Errors.ContainsKey(propertyName) ?
                Errors[propertyName] : Enumerable.Empty<string>();
        }
        protected virtual void OnErrorChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }
        protected void ClearErrors()
        {
            foreach (var propertyNmae in Errors.Keys.ToList())
            {
                Errors.Remove(propertyNmae);
                OnErrorChanged(propertyNmae);
            }
        }

        public string GetValidationError(string propertyName, bool isNameOnly = true)
        {
            if (ValidationErrors.Count < 1 || string.IsNullOrEmpty(propertyName)) return string.Empty;
            if (isNameOnly) // nameof return the last name after '.'
            {
                foreach (var k in ValidationErrors)
                {
                    var index = k.Key.LastIndexOf('.');
                    if (index < 0) continue;
                    if (!k.Key.Substring(index + 1, propertyName.Length).Equals(propertyName)) continue;
                    if (k.Value?.ErrorContent == null) continue;
                    return k.Value.ErrorContent + " of " + propertyName + "\n";
                }

                return string.Empty;
            }

            var sp = propertyName.Split('.');
            var n = sp.Length > 1 ? sp[^1] : propertyName; // TODO::sp.Length - 1 = ^1
            return ValidationErrors.TryGetValue(propertyName, out var error)
                ? error?.ErrorContent + " of " + n + "\n"
                : string.Empty;
        }

        public string GetError(string propertyName, bool isNameOnly = true)
        {
            var l = GetErrors(propertyName);
            var n = propertyName;
            if (isNameOnly)
            {
                var sp = propertyName.Split('.');
                n = sp.Length > 1 ? sp[^1] : propertyName; // TODO::sp.Length - 1 = ^1
            }
            StringBuilder res = new StringBuilder();
            //TODO:: this should be tested to see if enumerator is IDisposable or not
            var enumerator = l.GetEnumerator();
            while (enumerator.MoveNext())
            {
                if(enumerator.Current==null) continue;
                res.Append(enumerator.Current + " of " + n + "\n");
            }

            return res.ToString();
        }

    }
}
