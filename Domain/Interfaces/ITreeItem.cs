using System.Collections.ObjectModel;

namespace Domain.Interfaces;

public interface ITreeItem
{
    public string Title { get; set; }
    public List<ITreeItem> Children { get; set; }
    void Click();
}