namespace Domain.Interfaces;

public interface ITreeItem
{
    string Title { get; set; }
    void Click();
    List<ITreeItem> Children { get; set; }

    bool Selected { get; set; } 

    // Action<ITreeItem>? NotifyParent { get; set; }
}