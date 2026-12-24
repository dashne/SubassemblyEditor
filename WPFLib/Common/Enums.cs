namespace WPFLib.Common
{
    public enum DirectoryType
    {
        Drive,
        Folder,
        File
    }
    public enum DialogResultOkCancel
    {
        Ok, Cancel
    }
    public enum MyDialogResult
    {
        Yes, No
    }

    public enum NameCondition
    {
        Prefix,
        Full,
        Suffix,
        Contains
    }
    public enum ButtonSelectionImageType
    {
        BluePick,RedPick,PickObject//,NegPos
    }

    public enum DecimalCondition
    {
        Equal,EqualOrGreater,EqualOrSmaller,Greater,Smaller
    }
}
