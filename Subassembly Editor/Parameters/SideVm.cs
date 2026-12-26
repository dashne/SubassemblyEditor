using SEdit.Core;
using WPFLib.Common;

namespace Subassembly_Editor.Parameters
{
    /// <summary>The built-in Side parameter: only its value can change.</summary>
    public class SideVm : ViewModelBase
    {
        private SASide _value = SASide.None;

        public SASide Value
        {
            get => _value;
            set
            {
                SetProperty(ref _value, value);
                OnPropertyChanged("");
            }   // refresh the three buttons
        }

        // one switch per choice; a button that turns off sends false, so we ignore it
        public bool IsNone { get => Value == SASide.None; set { if (value) Value = SASide.None; } }
        public bool IsRight { get => Value == SASide.Right; set { if (value) Value = SASide.Right; } }
        public bool IsLeft { get => Value == SASide.Left; set { if (value) Value = SASide.Left; } }
    }
}