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
        Children.ForEach(c =>
        {
            System.Diagnostics.Debug.WriteLine("Should set all in next tier to false");
            c.Selected = false;
        }
        );
        Selected = !Selected;
        // Console.WriteLine($"Starting chain: CLick -> Selected = True -> OnSelectedChanged() -> OnRequestSelection.Invoke ");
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
