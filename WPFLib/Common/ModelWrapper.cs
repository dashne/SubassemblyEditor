using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using WPFLib.Interfaces;
using ValidationResult = System.ComponentModel.DataAnnotations.ValidationResult;

namespace WPFLib.Common
{
    public class ModelWrapper : NotifyDataErrorInfoBase,IValidatableObject,IValidateTrackingObject
    {
        public bool IsValid => !HasErrors && !HasValidationError;
        public List<string> GetValidationPropertyNames() => ValidationErrors.Keys.ToList();
        public List<string> GetErrorPropertyNames() => Errors.Keys.ToList();
        protected void SetValue<T>(ref T member, T val, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(member, val))
                return;
            member = val;
            OnPropertyChanged(propertyName);
            ValidateProperty();

        }
        private void ValidateProperty()
        {
            ClearErrors();
            var results = new List<ValidationResult>();
            var context = new ValidationContext(this);

            Validator.TryValidateObject(this, context, results, true);
            if (results.Any())
            {
                var propertyNames = results.SelectMany(r => r.MemberNames).Distinct().ToList();
                foreach (var propertyName in propertyNames)
                {
                    Errors[propertyName] = results
                        .Where(r => r.MemberNames.Contains(propertyName))
                        .Select(r => r.ErrorMessage)
                        .Distinct()
                        .ToList()!;
                    OnErrorChanged(propertyName);
                }
            }
            OnPropertyChanged(nameof(IsValid));
        }

        public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            yield break;
        }

        public void SetValidationError(string propertyName, ValidationError? ve)
        {
            if (ValidationErrors.TryGetValue(propertyName, out var v))
            {
                if (ve != null && v != null && v.ErrorContent.Equals(ve.ErrorContent))
                    return;
                if (ve == null) ValidationErrors.Remove(propertyName);
                else ValidationErrors[propertyName] = ve;
            }
            else if (ve == null) return;
            else ValidationErrors.Add(propertyName, ve);
            OnPropertyChanged(nameof(IsValid));
        }
    }
}
