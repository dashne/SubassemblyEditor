using SEdit.Core;
using WPFLib.Common;

namespace Subassembly_Editor.Parameters
{
    /// <summary>Composer's Packet Settings. Saved in the graph file and written into the .pkt.</summary>
    public class PktSettingsVm : ViewModelBase
    {
        /// <summary>What is written in the graph file. A new one holds the starting values.</summary>
        public sealed record Saved(string Name = "", string Description = "", int Major = 0, int Minor = 1);

        private string _name = "", _description = "";
        private int _major, _minor = 1;

        public Saved Snapshot() => new(_name.Trim(), _description, _major, _minor);

        public void Load(Saved data)
        {
            (_name, _description) = (data.Name, data.Description);
            (_major, _minor) = (data.Major, data.Minor);
            OnPropertyChanged("");   // refresh the whole panel
        }

        /// <summary>The name in the Tool Palette. Empty: the name of the .pkt file.</summary>
        public string Name
        {
            get => _name;
            set
            {
                SetProperty(ref _name, value);   // not trimmed here: you are still typing
                OnPropertyChanged(nameof(NameWarning));
                OnPropertyChanged(nameof(HasNameWarning));
            }
        }

        public string Description { get => _description; set => SetProperty(ref _description, value); }

        public int Major
        {
            get => _major;
            set
            {
                SetProperty(ref _major, Math.Max(0, value));
                OnPropertyChanged(nameof(Major));   // corrects the box after a negative number
            }
        }

        public int Minor
        {
            get => _minor;
            set
            {
                SetProperty(ref _minor, Math.Max(0, value));
                OnPropertyChanged(nameof(Minor));
            }
        }

        // the same rule as the export
        public string NameWarning => Name.Trim().Length == 0 ? "" : PktWriter.WhyBadName(Name.Trim());

        public bool HasNameWarning => NameWarning.Length > 0;
    }
}