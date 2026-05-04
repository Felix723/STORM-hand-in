using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain;
using Domain.Interfaces;

namespace Logic.ViewModels;

public partial class FilterTreeItemViewModel : ObservableObject, ITreeItem
{
    public string Title { get; set; }
    public List<ITreeItem> Children { get; set; } = [];

    [ObservableProperty]
    private bool _selected;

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

    //public voi

}
