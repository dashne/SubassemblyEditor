namespace WPFLib.Interfaces
{
    public interface ICheckableItem
    {
        string? Name { get; set; }
        bool IsChecked { get; set; }
    }
}
