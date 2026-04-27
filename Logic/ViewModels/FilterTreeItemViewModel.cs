using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Implementations;
using Domain.Interfaces;

namespace Logic.ViewModels;

public partial class FilterTreeItemViewModel : ObservableObject
{
    public string Title { get; }
    public List<FilterTreeItemViewModel> Children { get; }

    [ObservableProperty]
    private bool _selected;

    public FilterTreeItemViewModel(FilterItemDto source)
    {
        Title = source.Title;
        Children = source.Children
            .Cast<FilterItemDto>()
            .Select(c => new FilterTreeItemViewModel(c))
            .ToList();
    }

    [RelayCommand]
    public void Click()
    {
        Selected = !Selected;
        SetChildrenSelected(Children, Selected);
    }

    private static void SetChildrenSelected(IEnumerable<FilterTreeItemViewModel> children, bool value)
    {
        foreach (var child in children)
        {
            child.Selected = value;
            SetChildrenSelected(child.Children, value);
        }
    }
}
