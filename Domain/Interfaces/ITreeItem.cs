namespace Domain.Interfaces;

public interface ITreeItem
{
    string Title { get; }
    List<ITreeItem> Children { get; }
}