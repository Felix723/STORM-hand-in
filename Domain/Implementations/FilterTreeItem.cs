using CommunityToolkit.Mvvm.Input;
using Domain.Interfaces;

namespace Domain.Implementations;

public partial class FilterTreeItem : ITreeItem
{
    public string Title { get; set; } = string.Empty;
    public List<ITreeItem> Children { get; set; } = new();
    public bool IsParent => Children.Any();

    [RelayCommand]
    public void Click()
    {
        Console.WriteLine($"Set mainviewmodel selectedMenuItem to: {Title}");
    }
}