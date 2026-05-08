namespace Domain.Interfaces;

public interface ITreeItem
{
    string Title { get; }
    List<ITreeItem> Children { get; }
    bool? Selected { get; set; }

    // Action<ITreeItem>? NotifyParent { get; set; }
}