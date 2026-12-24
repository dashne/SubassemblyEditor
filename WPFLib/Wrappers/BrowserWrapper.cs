using System.ComponentModel.DataAnnotations;
using WPFLib.Common;

namespace WPFLib.Wrappers
{
    public class BrowserWrapper : ModelWrapper
    {
        private string? _fileListName;
        [Required(ErrorMessage = "This is Required")]
        public string? FileListName
        {
            get => _fileListName;
            set => SetValue(ref _fileListName , value);
        }                       
        
    }
}
