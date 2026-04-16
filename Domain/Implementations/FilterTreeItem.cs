using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Interfaces;

namespace Domain.Implementations;

public partial class FilterTreeItem : ObservableObject, ITreeItem
{
    public string Title { get; set; } = string.Empty;
    public List<ITreeItem> Children { get; set; } = [];
    [ObservableProperty]
    public bool _selected = false;

    
    [RelayCommand]
    public void Click()
    {
        Selected = !Selected;
        SetChildrenSelected(Children, Selected);
    }

    private static void SetChildrenSelected(IEnumerable<ITreeItem> children, bool value)
    {
        foreach (var child in children)
        {
            child.Selected = value;
            SetChildrenSelected(child.Children, value);
        }
    }
}
    // public Action<ITreeItem>? NotifyParent { get; set; }
    
    // partial void OnSelectedChanged(bool value)
    // {
    //     if (value) // Only notify when selected becomes true
    //     {
    //         NotifyParent?.Invoke(this);
    //     }
    // }
