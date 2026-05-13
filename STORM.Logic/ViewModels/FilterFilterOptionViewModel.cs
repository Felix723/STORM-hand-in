using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain;
using Domain.Interfaces;

namespace Logic.ViewModels;

public partial class FilterFilterOptionViewModel : ObservableObject, IFilterOption
{
    public string Title { get; set; }
    
    [ObservableProperty] public List<IFilterOption> _children = [];

    [ObservableProperty] private bool? _selected = false;
    
    [RelayCommand]
    public void Click()
    {
        Selected = !Selected;
        
        //Parent check
        if (Children.Count > 0)
        {
            Selected ??= true;
            SetChildrenSelected(Children, Selected);
        }
    }

    private static void SetChildrenSelected(IEnumerable<IFilterOption> children, bool? value)
    {
        foreach (var child in children)
        {
            
            child.Selected = value!.Value;//suppressing null to use for three state
            SetChildrenSelected(child.Children, value);
        }
    }

    partial void OnChildrenChanged(List<IFilterOption> value) // again used only for initilization as the reference to _children never changes
    {
        foreach (var child in value)
        {
            if (child is ObservableObject observableChild)
            {
                observableChild.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(IFilterOption.Selected))
                    {
                        UpdateStateFromChildren();
                    }
                };
            }
        }
    }

    public void UpdateStateFromChildren()
    {
        var anySelected = Children.Any(c => c.Selected != false);
        var allSelected = Children.All(c => c.Selected == true);

        if (allSelected) Selected = true;
        else if (anySelected) Selected = null; // Enter the null state
        else Selected = false;
    }
}
